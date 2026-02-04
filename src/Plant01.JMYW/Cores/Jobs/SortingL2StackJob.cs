using Microsoft.EntityFrameworkCore;

using Plant01.WCS.Cores.Drivers;

using Quartz;

namespace Plant01.WCS.Cores.Jobs
{
    [DisallowConcurrentExecution]
    public class SortingL2StackJob : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            // 启动时的时间/防篡改检查未通过则不运行功能
            if (!Instances.IsFeatureAllowed)
            {
                return;
            }
            if (context.MergedJobDataMap.Get("Data") is not Stacker plc)
            {
                return;
            }

            var plcData = plc.Data;

            if (!plcData.IsReady)
            {
                return;
            }

            if (!plcData.IsL2Scanned)
            {
                await plc.WriteL2ScanResetAsync();
                return;
            }

            string palletCode = plcData.L2Code;
            if (string.IsNullOrWhiteSpace(palletCode))
            {
                return;
            }

            string containerCode = plcData.L2ContainerCode;
            if (string.IsNullOrWhiteSpace(containerCode))
            {
                return;
            }
            var message = $"[ {plcData.UDID} ][ 叠盘 ] >>> [ 02线 ] {palletCode}";

            var dbContext = await Instances.GetDbContextAsync();

            var finalLayer = await dbContext.SortingBattery.DistinctBy(m => m.ContainerCode == containerCode).CountAsync() + 1;

            var count = await dbContext.SortingBattery
                .Where(m => m.PalletCode == palletCode)
                .Where(m => m.Location == 2)
                .Where(m => string.IsNullOrWhiteSpace(m.ContainerCode))
                .ExecuteUpdateAsync(e => e.SetProperty(p => p.ContainerCode, containerCode)
                                          .SetProperty(p => p.FinalLayer, (short)finalLayer));

            if (count == 0)
            {
                Instances.Logs.Add($"{message} >>> 未找到分拣数据");
                return;
            }

            await plc.WriteL2ScanConfirmAsync();

            Instances.Logs.Add($"{message} 扫码已确认");
        }
    }
}
