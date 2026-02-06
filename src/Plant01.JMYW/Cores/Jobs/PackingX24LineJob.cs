using Microsoft.EntityFrameworkCore;

using Plant01.Frameworks.Extensions;
using Plant01.Frameworks.Utilities;
using Plant01.Models;
using Plant01.WCS.Cores.Contexts.Tables;
using Plant01.WCS.Cores.Drivers;
using Plant01.WCS.Cores.Forms;
using Plant01.WCS.Cores.Forms.Entities;
using Plant01.WCS.Cores.Helpers;
using Plant01.WCS.Cores.Repositories;

using Quartz;

namespace Plant01.WCS.Cores.Jobs;

/// <summary>
/// 电芯获取
/// </summary>
[DisallowConcurrentExecution]
public class PackingX24LineJob : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        // 启动时的时间/防篡改检查未通过则不运行功能
        if (!Instances.IsFeatureAllowed)
        {
            return;
        }
        if (context.MergedJobDataMap.Get("Data") is not Yaskawa plc)
        {
            return;
        }

        var plcData = plc.Data;
        if (!plcData.IsReady)
        {
            return;
        }

        if (!plcData.X24ScanSuccess)
        {
            return;
        }

        // 料框号
        string palletCode = plcData.X24Code;
        if (string.IsNullOrWhiteSpace(palletCode))
        {
            return;
        }

        var message = $"[ {plcData.UDID} ][ 入站 ] >>> [ 24线 ] {palletCode}";

        var dbContext = await Instances.GetDbContextAsync();

        var device = await dbContext.PackingDevice.SingleAsync(m => m.LineCode == plcData.UDID);

        // 查询MES电芯数据
        Response<BatteryEntity[]> response;
        if (Instances.IsLocalRun && device.LineCode == "12J-CPBZ-124")
        {
            List<BatteryEntity> batteryEntities = new List<BatteryEntity>();
            var rng = Random.Shared;
            for (int i = 0; i < device.MaterialBoxRow * device.MaterialBoxColumn; i++)
            {
                //if (rng.NextDouble() < 0.8)
                if (true)
                {
                    //int originalSolt = (rng.NextDouble() < 0.8) ? i + 1 : 0; // 80% 概率为 i+1，20% 为 0
                    BatteryEntity batteryEntity = new BatteryEntity()
                    {
                        Identification = Guid.NewGuid().ToString(),
                        OriginalSolt = i + 1,
                    };
                    batteryEntities.Add(batteryEntity);

                }
            }
            response = Response<BatteryEntity[]>.ToSuccess(batteryEntities.ToArray());
        }
        else
        {
            response = await MesRepository.BatteryQuery(new MesBatteryQueryRequest
            {
                SiteCode = device.SiteCode,
                LineCode = device.LineCode,
                ProductType = device.ProductType,
                DeviceNo = device.DeviceNo,
                PalletCode = palletCode
            });
        }

        if (!response.IsSuccess)
        {
            Instances.Logs.Add($"{message} >>> {response.Message}");
            await plc.WriteX24FailureAsync();
            return;
        }

        if (response.Data.Length == 0)
        {
            Instances.Logs.Add($"{message} >>> 电芯数据为零");
            await plc.WriteX24FailureAsync();

            return;
        }

        try
        {
            // 删除剩余的电芯位置
            await dbContext.PackingBattery
                .Where(m => m.TransferSlot == null)
                .Where(m => m.FinalSlot == null)
                .Where(m => m.Location == 24)
                .Where(m => m.LineCode == device.LineCode)
                .ExecuteDeleteAsync();

            var batteries = response.Data.Select(m => new PackingBatteryTable
            {
                SiteCode = device.SiteCode,
                LineCode = device.LineCode,
                DeviceNo = device.DeviceNo,
                Location = 24,
                ProductType = device.ProductType,
                PalletCode = palletCode,
                Identification = m.Identification,
                OriginalSolt = m.OriginalSolt,
                InitialSlot = PackingHelper.ConvertSlotNumber(device.MaterialBoxRow, device.MaterialBoxColumn, m.OriginalSolt, device.LowerLeft)
            }).OrderBy(m => m.OriginalSolt).ToArray();

            await dbContext.PackingBattery.AddRangeAsync(batteries);
            await dbContext.SaveChangesAsync();

            // 电芯满数量(都按32个计算)
            bool[] batteryPos = new bool[32];
            // 槽位是否存在电芯
            byte[] batteryPosBytes = batteryPos.Select((v, idx) => batteries.Any(m => m.InitialSlot == idx + 1))
                .ToArray()
                .BooleanArrayToByteArray();

            await plc.WriteX24BatteryPosAsync(batteryPosBytes);

            await plc.WriteX24SuccessAsync();

            Instances.Logs.Add($"{message} >>> 数量：{batteries.Length}，位置：{batteryPosBytes.ByteArrayToHex()}");
        }
        catch (Exception ex)
        {
            LogUtility.LogError(ex, "PackingX24LineJob");

            Instances.Logs.Add($"{message} >>> 电芯位置处理失败");

            await plc.WriteX24FailureAsync();
        }
    }
}
