using Plant01.WCS.Cores.Drivers;

using Quartz;

namespace Plant01.WCS.Cores.Jobs
{
    /// <summary>
    /// 数据读取
    /// </summary>
    [DisallowConcurrentExecution]
    public class PackingReadDataJob : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            if (context.MergedJobDataMap.Get("Data") is not Yaskawa device)
            {
                return;
            }
            await device.ReadAsync();
        }
    }
}