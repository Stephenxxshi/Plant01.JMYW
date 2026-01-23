using Microsoft.EntityFrameworkCore;

using Quartz;

namespace Plant01.WCS.Cores.Jobs
{
    [DisallowConcurrentExecution]
    public class DbHistoricalClearJob : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            // 数据源
            var dbContext = await Instances.GetDbContextAsync();

            var date = DateTime.Now.AddDays(-7).Date;

            await dbContext.PackingBattery.Where(m => m.CreatedAt.Date <= date).ExecuteDeleteAsync();

            await dbContext.SortingBattery.Where(m => m.CreatedAt.Date <= date).ExecuteDeleteAsync();
        }
    }
}
