using System.Diagnostics;
using System.Net.Http;

using Newtonsoft.Json.Linq;

using Plant01.Frameworks.Extensions;
using Plant01.Frameworks.Utilities;
using Plant01.Models;
using Plant01.WCS.Cores.Forms;
using Plant01.WCS.Cores.Forms.Entities;

namespace Plant01.WCS.Cores.Repositories;

/// <summary>
/// 外部接口
/// </summary>
public static class MesRepository
{
    /// <summary>
    /// HttpClient
    /// </summary>
    private static HttpClient HttpClient { get; } = HttpClientUtility.DefaultClient;

    #region HttpPost
    /// <summary>
    /// HttpPost
    /// </summary>
    /// <param name="url">URL</param>
    /// <param name="parameter">参数</param>
    /// <returns></returns>
    private static async Task<Response<JToken>> HttpPost(string url, string parameter)
    {
        string result = string.Empty;

        Stopwatch st = new();
        try
        {
            st.Start();
            result = await HttpClient.PostJSONAsync(url, parameter);
            if (!result.TryParseJson(out JToken value))
            {
                return Response<JToken>.ToFail("invalid data format");
            }
            var success = value.GetBoolean("success");
            if (success != true)
            {
                return Response<JToken>.ToFail($"[ {value.GetString("code")} ] {value.GetString("message")}");
            }
            return Response<JToken>.ToSuccess(value.GetNode("rows"));
        }
        catch (Exception ex)
        {
            LogUtility.LogError(ex, $"POST >>> URL: {url} >>> Request: {parameter} >>> Response: {result}");
            return Response<JToken>.ToFail(ex.Message);
        }
        finally
        {
            st.Stop();
            LogUtility.LogDebug($"POST >>> 耗时：{st.ElapsedMilliseconds}ms >>> URL: {url} >>> Request: {parameter} >>> Response: {result}");
        }
    }
    #endregion

    #region 初始化
    /// <summary>
    /// 登录账号
    /// </summary>
    private static string Account { get; set; }
    /// <summary>
    /// 入站接口地址
    /// </summary>
    private static string PackInUrl { get; set; }
    /// <summary>
    /// 出站接口地址
    /// </summary>
    private static string PackOutUrl { get; set; }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="account">账号</param>
    /// <param name="packInUrl">入站接口地址</param>
    /// <param name="packOutUrl">出站接口地址</param>
    public static void Initialize(string account, string packInUrl, string packOutUrl)
    {
        Account = account;
        PackInUrl = packInUrl;
        PackOutUrl = packOutUrl;
    }
    #endregion

    #region 电池数据
    /// <summary>
    /// 电池数据
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public static async Task<Response<BatteryEntity[]>> BatteryQuery(MesBatteryQueryRequest request)
    {
        var dict = new Dictionary<string, object>()
        {
            { "siteCode", request.SiteCode},
            { "lineCode", request.LineCode},
            { "equipNum", request.DeviceNo},
            { "containerCode", request.PalletCode},
            { "productType", request.ProductType},
            { "userName", Account }
        };

        var response = await HttpPost(PackInUrl, dict.Serialize());
        if (!response.IsSuccess)
        {
            return Response<BatteryEntity[]>.ToFail(response.Message);
        }

        var entities = response.Data.AsArray().Select(m => new BatteryEntity
        {
            Identification = m.GetString("identification"),
            OriginalSolt = m.GetInt16("locationBat")
        }).OrderBy(m => m.OriginalSolt).ToArray();

        return Response<BatteryEntity[]>.ToSuccess(entities);
    }
    #endregion

    #region 电池打包
    /// <summary>
    /// 电池打包
    /// </summary>
    /// <param name="entity">打包数据</param>
    /// <returns></returns>
    public static async Task<Response<BatteryEntity[]>> BatteryPacking(MesBatteryPackingRequest request)
    {
        var dict = new Dictionary<string, object>()
        {
            { "siteCode", request.SiteCode },
            { "lineCode", request.LineCode },
            { "equipNum", request.DeviceNo },
            { "materialCode", request.MaterialCode },
            { "containerCode", request.ContainerCode },
            { "customer", request.Customer },
            { "supplier", request.Supplier },
            { "orderCode", request.OrderNumber },
            { "productDescription", $"{request.ProductName_1}{request.ProductName_2}{request.ProductName_3}" },
            { "model", request.ProductModel },
            { "dateManufacture", request.ProductionDate },
            { "lotSize", request.BatchQuantity },
            { "packagingQuantity", request.PackingQuantity },
            { "boxCode", request.BoxNumber },
            { "grade", request.Level },
            { "gradeVoltage", request.Voltage },
            { "internalResistance", request.Resistance },
            { "gradeCapacity", request.Capacity },
            { "groupCode", request.GroupNumber },
            { "notes", request.Remark },
            { "palletNumber", "" },
            { "cellDataVOList", request.Batteries.Select(m => new {
                                           identification = m.Identification,
                                           locationBat = $"{m.FinalLayer}-{m.FinalSlot}"
                                       }).ToArray()}
        };

        var response = await HttpPost(PackOutUrl, dict.Serialize());

        if (!response.IsSuccess)
        {
            return Response<BatteryEntity[]>.ToFail(response.Message);
        }

        var failedBatteries = response.Data.AsArray()
            .Where(m => m.GetBoolean("packResult") == false)
            .Select(m => new BatteryEntity
            {
                Identification = m.GetString("identification"),
                PackResult = m.GetString("packFalseReason")
            }).ToArray();

        return Response<BatteryEntity[]>.ToSuccess(failedBatteries);
    }
    #endregion
}