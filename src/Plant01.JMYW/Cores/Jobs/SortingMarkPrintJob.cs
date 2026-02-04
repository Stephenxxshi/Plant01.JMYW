using Microsoft.EntityFrameworkCore;

using Plant01.Frameworks.Utilities;
using Plant01.WCS.Cores.Drivers;
using Plant01.WCS.Cores.Helpers;

using Quartz;

namespace Plant01.WCS.Cores.Jobs
{
    [DisallowConcurrentExecution]
    public class SortingMarkPrintJob : IJob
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


            // 数据源
            var dbContext = await Instances.GetDbContextAsync();

            var marks = await dbContext.ShippingMark
                .Where(m => m.LineCode == plcData.UDID)
                .Where(m => m.IsPrinted == false)
                .OrderBy(m => m.Id)
                .ToArrayAsync();

            foreach (var mark in marks)
            {
                // 读取产线标签打印配置
                var label = await dbContext.ShippingMarkTemplate
                    .Where(m => m.LineCode == mark.LineCode)
                    .Where(m => m.Location == mark.Location)
                    .SingleAsync();

                var message = $"[ {mark.LineCode} ][ 打印 ] >>> [ {mark.Location:D2}线 ] {mark.BoxNumber}";

                // 标签文本
                if (!IOUtility.FileExists(label.TemplatePath))
                {
                    Instances.Logs.Add($"{message} >>> 标签文件不存在，本次打印任务跳过。");
                    continue;
                }

                var labels = await IOUtility.ReadLineAsync(label.TemplatePath);

                try
                {
                    for (var i = 1; i <= Instances.RequiredPrintQty; i++)
                    {
                        // 打印标签
                        await ZebraHelper.Print(label.IpAddress, label.Port, labels, mark);
                        await Task.Delay(500);
                    }
                    mark.IsPrinted = true;
                    mark.UpdatedAt = DateTime.Now;

                    dbContext.ShippingMark.Update(mark);

                    await dbContext.SaveChangesAsync();

                    Instances.Logs.Add($"{message} >>> 标签打印成功，共 [ {Instances.RequiredPrintQty} ] 张");
                }
                catch (TimeoutException)
                {
                    Instances.Logs.Add($"{message} >>> 标签打印失败，因为与打印机 [ {label.IpAddress} ] 通讯失败");
                }
                catch (Exception ex)
                {
                    LogUtility.LogError(ex, "标签打印失败");
                    Instances.Logs.Add($"{message} >>> 标签打印失败，{ex.Message}  >>> {label.IpAddress}");
                }
            }
        }
    }
}
