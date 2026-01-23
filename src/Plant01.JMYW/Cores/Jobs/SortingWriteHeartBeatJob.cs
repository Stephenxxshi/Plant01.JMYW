using Plant01.WCS.Cores.Drivers;

using Quartz;

namespace Plant01.WCS.Cores.Jobs
{
    [DisallowConcurrentExecution]
    public class SortingWriteHeartBeatJob : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            if (context.MergedJobDataMap.Get("Data") is not Stacker device)
            {
                return;
            }
            await device.WriteHeartBeatAsync();
        }
    }
}