using Microsoft.EntityFrameworkCore;

using Plant01.WCS.Cores.Drivers;

using Quartz;

namespace Plant01.WCS.Cores.Jobs
{
    [DisallowConcurrentExecution]
    public class SortingL1StackJob : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            if (context.MergedJobDataMap.Get("Data") is not Stacker plc)
            {
                return;
            }

            var plcData = plc.Data;

            if (!plcData.IsReady)
            {
                return;
            }

            if (!plcData.IsL1Scanned)
            {
                await plc.WriteL1ScanResetAsync();
                return;
            }

            string palletCode = plcData.L1Code;
            if (string.IsNullOrWhiteSpace(palletCode))
            {
                return;
            }

            string containerCode = plcData.L1ContainerCode;
            if (string.IsNullOrWhiteSpace(containerCode))
            {
                return;
            }
            var message = $"[ {plcData.UDID} ][ 叠盘 ] >>> [ 01线 ] {palletCode}";

            var dbContext = await Instances.GetDbContextAsync();

            var finalLayer = await dbContext.SortingBattery.DistinctBy(m => m.ContainerCode == containerCode).CountAsync() + 1;

            var count = await dbContext.SortingBattery
                .Where(m => m.PalletCode == palletCode)
                .Where(m => m.Location == 1)
                .Where(m => string.IsNullOrWhiteSpace(m.ContainerCode))
                .ExecuteUpdateAsync(e => e.SetProperty(p => p.ContainerCode, containerCode)
                                          .SetProperty(p => p.FinalLayer, (short)finalLayer));

            if (count == 0)
            {
                Instances.Logs.Add($"{message} >>> 未找到分拣数据");
                return;
            }

            await plc.WriteL1ScanConfirmAsync();

            Instances.Logs.Add($"{message} 扫码已确认");
        }
    }
}
