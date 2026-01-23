using System.ComponentModel.DataAnnotations.Schema;

using Microsoft.EntityFrameworkCore;

namespace Plant01.WCS.Cores.Contexts.Tables
{
    [Table("shipping_mark_template")]
    [Comment("唛头标签")]
    [Index(nameof(LineCode), nameof(Location), IsUnique = true)]
    public class ShippingMarkTemplateTable : CommonFields
    {
        [Comment("产线编号"), Column(Order = 1)]
        public string LineCode { get; set; }

        [Comment("产线位置"), Column(Order = 2)]
        public int Location { get; set; }

        [Comment("打印机IP"), Column(Order = 3)]
        public string IpAddress { get; set; }

        [Comment("打印机端口"), Column(Order = 4)]
        public int Port { get; set; }

        [Comment("客户订单号"), Column(Order = 5)]
        public string OrderNumber { get; set; }

        [Comment("物料代码"), Column(Order = 6)]
        public string? MaterialCode { get; set; }

        [Comment("客户名"), Column(Order = 7)]
        public string? Customer { get; set; }

        [Comment("供应商"), Column(Order = 8)]
        public string? Supplier { get; set; }

        [Comment("产品型号"), Column(Order = 9)]
        public string? ProductModel { get; set; }

        [Comment("产品名称_1"), Column(Order = 10)]
        public string? ProductName_1 { get; set; }

        [Comment("产品名称_2"), Column(Order = 11)]
        public string? ProductName_2 { get; set; }

        [Comment("产品名称_3"), Column(Order = 12)]
        public string? ProductName_3 { get; set; }

        [Comment("批数量"), Column(Order = 13)]
        public int BatchQuantity { get; set; }

        [Comment("档位"), Column(Order = 14)]
        public string? Level { get; set; }

        [Comment("电压(mV)"), Column(Order = 15)]
        public string? Voltage { get; set; }

        [Comment("内阻(mΩ)"), Column(Order = 16)]
        public string? Resistance { get; set; }

        [Comment("容量(Ah)"), Column(Order = 17)]
        public string? Capacity { get; set; }

        [Comment("RoHS"), Column(Order = 18)]
        public string? RoHS { get; set; }

        [Comment("备注"), Column(Order = 19)]
        public string? Remark { get; set; }

        [Comment("标签路径"), Column(Order = 20)]
        public string? TemplatePath { get; set; }
    }
}
