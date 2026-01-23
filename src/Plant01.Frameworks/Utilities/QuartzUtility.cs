using Quartz;
using Quartz.Logging;

namespace Plant01.Frameworks.Utilities
{
    public static class QuartzUtility
    {
        /// <summary>
        /// 调度器
        /// </summary>
        private static IScheduler Scheduler { get; set; }
        /// <summary>
        /// 静态构造
        /// </summary>
        static QuartzUtility()
        {
            LogProvider.IsDisabled = true;
        }

        #region 初始化
        /// <summary>
        /// 初始化
        /// </summary>
        private static async Task Initialization()
        {
            Scheduler = await SchedulerBuilder.Create()
                .UseDefaultThreadPool(x => x.MaxConcurrency = 30)
                .BuildScheduler();
        }
        #endregion

        #region 开始调度
        /// <summary>
        /// 开始调度
        /// </summary>
        /// <returns></returns>
        public static async Task StartAsync()
        {
            if (Scheduler == null || Scheduler.IsStarted)
            {
                await Initialization();
            }
            await Scheduler.Start();
        }
        #endregion

        #region 关闭调度
        /// <summary>
        /// 关闭调度
        /// </summary>
        /// <returns></returns>
        public static async Task ShutdownAsync()
        {
            if (Scheduler == null || Scheduler.IsShutdown)
            {
                return;
            }
            await Scheduler.Shutdown(true);
        }
        #endregion

        #region 添加任务
        /// <summary>
        /// 添加任务
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="cronExpression">cron表达式</param>
        /// <param name="data">数据</param>
        /// <returns></returns>
        public static async Task AddWithCron<T>(string groupName, string cronExpression, params (string key, object value)[] dataMaps) where T : IJob
        {
            if (!CronExpression.IsValidExpression(cronExpression))
            {
                return;
            }

            var map = new JobDataMap();
            if (dataMaps.Length > 0)
            {
                foreach (var (key, value) in dataMaps)
                {
                    map.Put(key, value);
                }
            }

            var jobName = $"{typeof(T).Name}_{Guid.NewGuid():n}";

            IJobDetail job = JobBuilder.Create<T>()
                .WithIdentity(jobName, groupName)
                .SetJobData(map)
                .Build();

            ICronTrigger trigger = (ICronTrigger)TriggerBuilder.Create()
                .WithIdentity($"{jobName}_Trigger", groupName)
                .WithCronSchedule(cronExpression, s => s.WithMisfireHandlingInstructionDoNothing())
                .ForJob(job)
                .Build();

            await Scheduler.ScheduleJob(job, trigger);
        }
        #endregion

        #region 添加任务
        /// <summary>
        /// 添加任务
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ts">TimeSpan</param>
        /// <param name="data">数据</param>
        /// <returns></returns>
        public static async Task AddWithSimple<T>(string groupName, TimeSpan ts, params (string key, object value)[] dataMaps) where T : IJob
        {
            var map = new JobDataMap();
            if (dataMaps.Length > 0)
            {
                foreach (var (key, value) in dataMaps)
                {
                    map.Put(key, value);
                }
            }

            var jobName = $"{typeof(T).Name}_{Guid.NewGuid():n}";

            IJobDetail job = JobBuilder.Create<T>()
                .WithIdentity(jobName, groupName)
                .SetJobData(map)
                .Build();

            ISimpleTrigger trigger = (ISimpleTrigger)TriggerBuilder.Create()
                .WithIdentity($"{jobName}_Trigger", groupName)
                .WithSimpleSchedule(s => s.WithInterval(ts).RepeatForever().WithMisfireHandlingInstructionNowWithRemainingCount())
                .ForJob(job)
                .Build();

            await Scheduler.ScheduleJob(job, trigger);
        }
        #endregion
    }
}
