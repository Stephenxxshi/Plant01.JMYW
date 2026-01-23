namespace Plant01.WCS.Cores.Forms
{
    /// <summary>
    /// MES电芯数据获取
    /// </summary>
    public class MesBatteryQueryRequest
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
        /// 产品类型
        /// </summary>
        public string ProductType { get; set; } = "NA";
        /// <summary>
        /// 料框号
        /// </summary>
        public string PalletCode { get; set; }
    }
}
