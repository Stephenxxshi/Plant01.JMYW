using Microsoft.EntityFrameworkCore;

using Plant01.WCS.Cores.Drivers;
using Plant01.WCS.Cores.Helpers;

using Quartz;

namespace Plant01.WCS.Cores.Jobs;

/// <summary>
/// 放置完成
/// </summary>
[DisallowConcurrentExecution]
[PersistJobDataAfterExecution]
public class PackingGrabJob : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        // 启动时的时间/防篡改检查未通过则不运行功能
        if (!Instances.IsFeatureAllowed)
        {
            return;
        }
        var jobDataMap = context.JobDetail.JobDataMap;

        if (jobDataMap.Get("Data") is not Yaskawa plc)
        {
            return;
        }

        var plcData = plc.Data;

        if (!plcData.IsReady)
        {
            return;
        }

        if (!plcData.IsPutCompleted)
        {
            jobDataMap.Put("Grabbed", false);
            return;
        }

        // 判断是否已处理
        jobDataMap.TryGetBooleanValue("Grabbed", out bool putCompleted);
        if (putCompleted)
        {
            return;
        }

        var message = $"[ {plcData.UDID} ][ 抓取 ]";

        // 获取电池放置位置 1. 托盘 2. 缓存台
        var destination = plcData.PutDestination;
        if (destination != 1 && destination != 2)
        {
            //Instances.Logs.Add($"{message} >>> 终点位置无效");
            return;
        }

        var dbContext = await Instances.GetDbContextAsync();

        // 获取设备信息
        var device = await dbContext.PackingDevice.SingleAsync(m => m.LineCode == plcData.UDID);

        // 转换PLC抓取数据 -> 抓取位置、电芯槽位
        Instances.Logs.Add($"{message} >>> 解析抓取数据");
        PackingHelper.ParseGrabbedSegment(plcData.GrabbedSegment, plcData.GrabbedArray, out short grabPosition, out int[] grabSlots);
        Instances.Logs.Add($"{message} >>> 最终抓取位置：{grabPosition}线，电芯槽位：{string.Join("，", grabSlots)}");
        // 托盘
        if (destination == 1)
        {
            Instances.Logs.Add($"{message} >>> 抓到托盘");
            if (!plcData.X09ScanSuccess)
            {
                Instances.Logs.Add($"{message} >>> [ 09线 ] 未识别到读码信号");
                return;
            }

            var containerCode = plcData.X09Code;
            if (string.IsNullOrWhiteSpace(containerCode))
            {
                Instances.Logs.Add($"{message} >>> [ 09线 ] 托盘码为空");
                return;
            }

            // 转换PLC放置数据 -> 放置层、放置槽位
            //PackingHelper.ParsePutSegment(device.ProductType, plcData.PutSegment, plcData.GrabbedArray, out short floor, out short[] putSlots);
            var (floor, putSlots) = PackingHelper.GetSegmentElements(device.Lay, device.PalletRowCount,device.PalletColumnCount, plcData.PutSegment, plcData.GrabbedArray);

            if (grabSlots.Length != putSlots.Length)
            {
                Instances.Logs.Add($"{message} >>> 抓取电芯：{grabSlots.Length} 个，放置电芯：{putSlots.Length}个，比对不通过");
                return;
            }

            string tmp = string.Join(',', grabSlots);
            Instances.Logs.Add($"{message} >>> 抓取电芯详情： {tmp}");
            // 获取电芯
            var query = dbContext.PackingBattery
                .Where(m => m.LineCode == device.LineCode)
                .Where(m => m.FinalSlot == null);

            // 从中转台上抓取
            var startPosition = string.Empty;
            if (grabPosition == 3)
            {
                query = query
                    .Where(m => grabSlots.Contains((short)m.TransferSlot))
                    .OrderBy(m => m.TransferSlot);

                startPosition = "[ 中转台 ]";
            }
            else // 从入站口抓取
            {
                query = query
                    .Where(m => grabSlots.Contains(m.InitialSlot))
                    .Where(m => m.TransferSlot == null)
                    .Where(m => m.Location == grabPosition)
                    .OrderBy(m => m.InitialSlot);

                startPosition = $"[ {grabPosition}线 ]";
            }

            var batteries = await query.ToArrayAsync();
            string join = string.Join(',', batteries.Select(o => o.Identification));
            Instances.Logs.Add($"{message} >>> 查询到电芯数据 >>> {join} ");
            if (batteries.Length != putSlots.Length)
            {
                Instances.Logs.Add($"{message} >>> 电芯记录：{batteries.Length} 个，放置电芯：{putSlots.Length}个，比对不通过");
                return;
            }

            for (var i = 0; i < batteries.Length; i++)
            {
                batteries[i].ContainerCode = containerCode;
                batteries[i].FinalLayer = floor;
                batteries[i].FinalSlot = putSlots[i];
                batteries[i].TransferSlot = null;
                batteries[i].UpdatedAt = DateTime.Now;
            }
            dbContext.PackingBattery.UpdateRange(batteries);
            await dbContext.SaveChangesAsync();

            Instances.Logs.Add($"{message} >>> {startPosition} {string.Join('，', grabSlots)} 至 [ 托盘 {floor} 层 ] {string.Join("，", putSlots)}");
        }
        else // 去缓存台
        {
            if (grabPosition != 20 && grabPosition != 24)
            {
                //Instances.Logs.Add($"{message} >>> 起点位置无效");
                return;
            }
            Instances.Logs.Add($"{message} >>> 抓到缓存台");
            // 获取电芯
            var batteries = await dbContext.PackingBattery
                .Where(m => m.LineCode == device.LineCode)
                .Where(m => m.Location == grabPosition)
                .Where(m => m.TransferSlot == null)
                .Where(m => m.FinalSlot == null)
                .Where(m => grabSlots.Contains(m.InitialSlot))
                .OrderBy(m => m.InitialSlot)
                .ToArrayAsync();


            var transferSegmentStart = plcData.TransferSegmentStart;

            int[] transferSlots = [.. grabSlots.Select((v, idx) => transferSegmentStart + idx)];

            if (!device.Clockwise)
            {
                batteries = [.. batteries.OrderByDescending(m => m.InitialSlot)];
                transferSlots = [.. transferSlots.OrderByDescending(m => m)];
            }

            foreach (var battery in batteries)
            {
                battery.TransferSlot = transferSegmentStart++;
                battery.UpdatedAt = DateTime.Now;
            }

            dbContext.PackingBattery.UpdateRange(batteries);
            await dbContext.SaveChangesAsync();

            Instances.Logs.Add($"{message} >>> [ {grabPosition}线 ] {string.Join('，', grabSlots)} 至 [ 中转台 ] {string.Join('，', transferSlots)}");
        }

        await plc.WriteGrabCompletedAsync();
        Instances.Logs.Add("抓取结束！！！！！");
        jobDataMap.Put("Grabbed", true);
    }
}
