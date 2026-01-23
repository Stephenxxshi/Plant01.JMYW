using Plant01.WCS.Cores.Forms.Entities;

namespace Plant01.WCS.Cores.Forms
{
    public class MesBatteryPackingRequest
    {
        /// <summary>
        /// 工厂代码
        /// </summary>
        public string SiteCode { get; set; }
        /// <summary>
        /// 产线编号
        /// </summary>
        public string LineCode { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string DeviceNo { get; set; }
        /// <summary>
        /// 箱号
        /// </summary>
        public string BoxNumber { get; set; }
        /// <summary>
        /// 托盘码(箱唛)x	
        /// </summary>
        public string ContainerCode { get; set; }
        /// <summary>
        /// 组号
        /// </summary>
        public int GroupNumber { get; set; }
        /// <summary>
        /// 客户订单号
        /// </summary>
        public string OrderNumber { get; set; }
        /// <summary>
        /// 物料代码
        /// </summary>
        public string MaterialCode { get; set; }
        /// <summary>
        /// 客户名
        /// </summary>
        public string Customer { get; set; }
        /// <summary>
        /// 供应商
        /// </summary>
        public string Supplier { get; set; }
        /// <summary>
        /// 产品型号
        /// </summary>
        public string ProductModel { get; set; }
        /// <summary>
        /// 产品名称
        /// </summary>
        public string ProductName_1 { get; set; }
        /// <summary>
        /// 产品名称
        /// </summary>
        public string ProductName_2 { get; set; }
        /// <summary>
        /// 产品名称
        /// </summary>
        public string ProductName_3 { get; set; }
        /// <summary>
        /// 生产日期
        /// </summary>
        public string ProductionDate { get; set; }
        /// <summary>
        /// 批数量
        /// </summary>
        public int BatchQuantity { get; set; }
        /// <summary>
        /// 包装数量
        /// </summary>
        public int PackingQuantity { get; set; }
        /// <summary>
        /// 档位
        /// </summary>
        public string Level { get; set; }
        /// <summary>
        /// 电压(mV)
        /// </summary>
        public string Voltage { get; set; }
        /// <summary>
        /// 内阻(mΩ)
        /// </summary>
        public string Resistance { get; set; }
        /// <summary>
        /// 容量(Ah)
        /// </summary>
        public string Capacity { get; set; }
        /// <summary>
        /// RoHS
        /// </summary>
        public string RoHS { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 电芯数据
        /// </summary>
        public BatteryEntity[] Batteries { get; set; }
    }
}
