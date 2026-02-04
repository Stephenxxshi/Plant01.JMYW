using Microsoft.EntityFrameworkCore;

using Plant01.Frameworks.Utilities;
using Plant01.WCS.Cores.Contexts.Tables;
using Plant01.WCS.Cores.Drivers;
using Plant01.WCS.Cores.Forms;
using Plant01.WCS.Cores.Forms.Entities;
using Plant01.WCS.Cores.Repositories;

using Quartz;

namespace Plant01.WCS.Cores.Jobs
{
    [DisallowConcurrentExecution]
    public class SortingL2DeliveryJob : IJob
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

            if (!plcData.IsL2Delivery)
            {
                await plc.WriteL2DeliveryResetAsync();
                return;
            }

            string containerCode = plcData.L2ContainerCode;
            if (string.IsNullOrWhiteSpace(containerCode))
            {
                return;
            }

            var message = $"[ {plcData.UDID} ][ 出站 ] >>> [ 02线 ] {containerCode}";

            // 数据源
            var dbContext = await Instances.GetDbContextAsync();

            var isPacked = await dbContext.ShippingMark.AnyAsync(m => m.ContainerCode == containerCode);
            if (isPacked)
            {
                Instances.Logs.Add($"{message} >>> 打包记录已存在");
                return;
            }

            // 查询该托盘下的电芯数据
            var batteries = await dbContext.SortingBattery
                .Where(m => m.ContainerCode == containerCode)
                .Select(m => new
                {
                    m.Identification,
                    m.FinalLayer,
                    m.OriginalSolt
                })
                .ToArrayAsync();

            if (batteries.Length == 0)
            {
                Instances.Logs.Add($"{message} >>> 未找到电芯码盘数据");
                return;
            }

            try
            {
                var device = await dbContext.SortingDevice.SingleAsync(m => m.LineCode == plcData.UDID);

                var label = await dbContext.ShippingMarkTemplate.SingleAsync(m => m.LineCode == device.LineCode && m.Location == 2);

                var dailyQty = await dbContext.ShippingMark.CountAsync(m => DateTime.Now.Date == m.CreatedAt.Date) + 1;
                var totalQty = await dbContext.ShippingMark.CountAsync(m => m.OrderNumber == label.OrderNumber) + 1;

                // 12JXMZ(固定)+年月日(yyyyMMdd)+四位流水号(每天从0001开始)
                var boxNumber = $"12JXMZ{DateTime.Now:yyyyMMdd}{dailyQty.ToString().PadLeft(4, '0')}";

                #region DB
                var mark = new ShippingMarkTable
                {
                    SiteCode = device.SiteCode,
                    LineCode = device.LineCode,
                    DeviceNo = device.DeviceNo,
                    Location = 2,
                    BoxNumber = boxNumber,
                    GroupNumber = totalQty,
                    MaterialCode = label.MaterialCode,
                    ContainerCode = containerCode,
                    Customer = label.Customer,
                    Supplier = label.Supplier,
                    OrderNumber = label.OrderNumber,
                    ProductName_1 = label.ProductName_1,
                    ProductName_2 = label.ProductName_2,
                    ProductName_3 = label.ProductName_3,
                    ProductModel = label.ProductModel,
                    ProductionDate = DateTime.Now.ToString("yyyy年MM月dd日"),
                    BatchQuantity = label.BatchQuantity,
                    Level = label.Level,
                    Voltage = label.Voltage,
                    Resistance = label.Resistance,
                    Capacity = label.Capacity,
                    Remark = label.Remark,
                    RoHS = label.RoHS,
                    PackingQuantity = batteries.Length
                };
                await dbContext.ShippingMark.AddAsync(mark);
                await dbContext.SaveChangesAsync();

                #endregion

                #region MES
                var request = new MesBatteryPackingRequest
                {
                    DeviceNo = device.DeviceNo,
                    SiteCode = device.SiteCode,
                    LineCode = device.LineCode,
                    BoxNumber = mark.BoxNumber,
                    GroupNumber = mark.GroupNumber,
                    MaterialCode = mark.MaterialCode,
                    ContainerCode = mark.ContainerCode,
                    Customer = mark.Customer,
                    Supplier = mark.Supplier,
                    OrderNumber = mark.OrderNumber,
                    ProductName_1 = mark.ProductName_1,
                    ProductName_2 = mark.ProductName_2,
                    ProductName_3 = mark.ProductName_3,
                    ProductModel = mark.ProductModel,
                    ProductionDate = mark.ProductionDate,
                    BatchQuantity = mark.BatchQuantity,
                    Level = mark.Level,
                    Voltage = mark.Voltage,
                    Resistance = mark.Resistance,
                    Capacity = mark.Capacity,
                    Remark = mark.Remark,
                    RoHS = mark.RoHS,
                    PackingQuantity = mark.PackingQuantity,
                    Batteries = [.. batteries.Select(m => new BatteryEntity
                    {
                        Identification = m.Identification,
                        FinalLayer = m.FinalLayer,
                        FinalSlot = m.OriginalSolt
                    })]
                };

                var response = await MesRepository.BatteryPacking(request);
                if (!response.IsSuccess)
                {
                    Instances.Logs.Add($"{message} >>> 箱唛 [ {request.BoxNumber} ] 打包失败，：{response.Message ?? "MES无错误信息反馈"}");
                    return;
                }

                #region 结果
                var failQty = response.Data.Length;
                if (failQty != 0)
                {
                    foreach (var item in response.Data)
                    {
                        await dbContext.SortingBattery.Where(m => m.Identification == item.Identification)
                            .ExecuteUpdateAsync(e => e.SetProperty(p => p.PackResult, item.PackResult)
                                                      .SetProperty(p => p.UpdatedAt, DateTime.Now));
                    }

                    await dbContext.ShippingMark.Where(m => m.BoxNumber == mark.BoxNumber)
                        .ExecuteUpdateAsync(e => e.SetProperty(p => p.PackingQuantity, p => p.PackingQuantity - failQty));
                }
                #endregion

                #endregion

                Instances.Logs.Add($"{message} >>> 箱唛 [ {mark.BoxNumber} ] 打包完成，失败：{failQty} 个");

                await plc.WriteL2DeliveryConfirmAsync();
            }
            catch (Exception ex)
            {
                LogUtility.LogError(ex, "SortingL2DeliveryJob");
                Instances.Logs.Add($"{message} >>> {ex.Message}");
            }
        }
    }
}
