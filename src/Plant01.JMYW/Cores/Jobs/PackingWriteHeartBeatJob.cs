using Plant01.WCS.Cores.Drivers;

using Quartz;

namespace Plant01.WCS.Cores.Jobs
{
    /// <summary>
    /// 写入心跳任务
    /// </summary>
    [DisallowConcurrentExecution]
    public class PackingWriteHeartBeatJob : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            if (context.MergedJobDataMap.Get("Data") is not Yaskawa device)
            {
                return;
            }
            await device.WriteHeartBeatAsync();
        }
    }
}