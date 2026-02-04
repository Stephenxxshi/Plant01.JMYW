using Microsoft.EntityFrameworkCore;

using Plant01.Frameworks.Utilities;
using Plant01.WCS.Cores.Contexts.Tables;
using Plant01.WCS.Cores.Drivers;
using Plant01.WCS.Cores.Forms;
using Plant01.WCS.Cores.Repositories;

using Quartz;

namespace Plant01.WCS.Cores.Jobs
{
    [DisallowConcurrentExecution]
    [PersistJobDataAfterExecution]
    public class SortingRouteJob : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            // 启动时的时间/防篡改检查未通过则不运行功能
            if (!Instances.IsFeatureAllowed)
            {
                return;
            }
            var jobDataMap = context.JobDetail.JobDataMap;

            if (jobDataMap.Get("Data") is not Stacker plc)
            {
                return;
            }

            var plcData = plc.Data;

            if (!plcData.IsReady)
            {
                return;
            }

            if (!plcData.IsScanned)
            {
                jobDataMap.Put("ScannedCode", string.Empty);
                await plc.WriteSortingResetAsync();
                return;
            }

            // 料框号
            string palletCode = plcData.ScannedCode;
            if (string.IsNullOrWhiteSpace(palletCode))
            {
                return;
            }

            // 判断是否已处理
            jobDataMap.TryGetString("ScannedCode", out string _scannedCode);
            if (palletCode.Equals(_scannedCode))
            {
                return;
            }


            var message = $"[ {plcData.UDID} ][ 分拣 ] >>> {palletCode}";

            var dbContext = await Instances.GetDbContextAsync();

            var device = await dbContext.SortingDevice
                .Include(e => e.L1BatteryModel)
                .Include(e => e.L2BatteryModel)
                .Select(m => new
                {
                    m.SiteCode,
                    m.LineCode,
                    m.DeviceNo,
                    L1IdentityCode = m.L1BatteryModel.IdentityCode,
                    L1ProductModel = m.L1BatteryModel.ProductModel,
                    L2IdentityCode = m.L2BatteryModel.IdentityCode,
                    L2ProductModel = m.L2BatteryModel.ProductModel,
                })
                .SingleAsync(m => m.LineCode == plcData.UDID);

            var response = await MesRepository.BatteryQuery(new MesBatteryQueryRequest
            {
                SiteCode = device.SiteCode,
                LineCode = device.LineCode,
                DeviceNo = device.DeviceNo,
                PalletCode = palletCode
            });

            if (!response.IsSuccess)
            {
                Instances.Logs.Add($"{message} >>> {response.Message}");
                await plc.WriteSortingResultAsync(false);
                return;
            }

            if (response.Data.Length == 0)
            {
                Instances.Logs.Add($"{message} >>> 电芯数据为零");
                await plc.WriteSortingResultAsync(false);
                return;
            }

            try
            {
                var identifications = response.Data.Select(m => m.Identification.Substring(5, 2));

                if (identifications.All(m => m.Equals(device.L1IdentityCode))) // 分拣 1 线
                {
                    var batteries = response.Data.Select(m => new SortingBatteryTable
                    {
                        SiteCode = device.SiteCode,
                        LineCode = device.LineCode,
                        DeviceNo = device.DeviceNo,
                        Location = 1,
                        ProductType = device.L1ProductModel,
                        PalletCode = palletCode,
                        Identification = m.Identification,
                        OriginalSolt = m.OriginalSolt
                    }).OrderBy(m => m.OriginalSolt).ToArray();

                    await dbContext.SortingBattery.AddRangeAsync(batteries);
                    await dbContext.SaveChangesAsync();

                    await plc.WriteSortingResultAsync(true, 1);

                    Instances.Logs.Add($"{message} >>> 电芯刻码：{device.L1IdentityCode} >> 分流 [ 01 ] 线");

                    jobDataMap.Put("ScannedCode", palletCode);
                }
                else if (identifications.All(m => m.Equals(device.L2IdentityCode))) // 分拣 2 线
                {
                    var batteries = response.Data.Select(m => new SortingBatteryTable
                    {
                        SiteCode = device.SiteCode,
                        LineCode = device.LineCode,
                        DeviceNo = device.DeviceNo,
                        Location = 2,
                        ProductType = device.L2ProductModel,
                        PalletCode = palletCode,
                        Identification = m.Identification,
                        OriginalSolt = m.OriginalSolt
                    }).OrderBy(m => m.OriginalSolt).ToArray();

                    await dbContext.SortingBattery.AddRangeAsync(batteries);
                    await dbContext.SaveChangesAsync();

                    await plc.WriteSortingResultAsync(true, 2);

                    Instances.Logs.Add($"{message} >>> 电芯刻码：{device.L2IdentityCode} >> 分流 [ 02 ] 线");

                    jobDataMap.Put("ScannedCode", palletCode);
                }
                else
                {
                    Instances.Logs.Add($"{message} >>> 电芯刻码：{string.Join(",", identifications.Distinct())}，未匹配分流线路");
                    await plc.WriteSortingResultAsync(false);
                }
            }
            catch (Exception ex)
            {
                Instances.Logs.Add($"{message} >>> 分拣异常");
                LogUtility.LogError(ex, "分拣");
            }
        }
    }
}
