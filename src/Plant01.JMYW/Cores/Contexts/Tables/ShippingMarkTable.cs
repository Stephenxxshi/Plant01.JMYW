using System.ComponentModel.DataAnnotations.Schema;

using Microsoft.EntityFrameworkCore;

namespace Plant01.WCS.Cores.Contexts.Tables
{
    [Table("shipping_mark")]
    [Comment("唛头")]
    [Index(nameof(ContainerCode), IsUnique = true)]
    [Index(nameof(BoxNumber), IsUnique = true)]
    [Index(nameof(OrderNumber))]
    [Index(nameof(LineCode))]
    public class ShippingMarkTable : ExtendFields
    {
        [Comment("产线位置"), Column(Order = 1)]
        public int Location { get; set; }

        [Comment("箱号"), Column(Order = 2)]
        public string BoxNumber { get; set; }

        [Comment("托盘码"), Column(Order = 3)]
        public string ContainerCode { get; set; }

        [Comment("组号"), Column(Order = 4)]
        public int GroupNumber { get; set; }

        [Comment("客户订单号"), Column(Order = 5)]
        public string OrderNumber { get; set; }

        [Comment("物料代码"), Column(Order = 6)]
        public string MaterialCode { get; set; }

        [Comment("客户名"), Column(Order = 7)]
        public string Customer { get; set; }

        [Comment("供应商"), Column(Order = 8)]
        public string Supplier { get; set; }

        [Comment("产品型号"), Column(Order = 9)]
        public string ProductModel { get; set; }

        [Comment("产品名称_1"), Column(Order = 10)]
        public string ProductName_1 { get; set; }

        [Comment("产品名称_2"), Column(Order = 11)]
        public string ProductName_2 { get; set; }

        [Comment("产品名称_3"), Column(Order = 12)]
        public string ProductName_3 { get; set; }

        [Comment("生产日期"), Column(Order = 13)]
        public string ProductionDate { get; set; }

        [Comment("批数量"), Column(Order = 14)]
        public int BatchQuantity { get; set; }

        [Comment("包装数量"), Column(Order = 15)]
        public int PackingQuantity { get; set; }

        [Comment("档位"), Column(Order = 16)]
        public string Level { get; set; }

        [Comment("电压(mV)"), Column(Order = 17)]
        public string Voltage { get; set; }

        [Comment("内阻(mΩ)"), Column(Order = 18)]
        public string Resistance { get; set; }

        [Comment("容量(Ah)"), Column(Order = 19)]
        public string Capacity { get; set; }

        [Comment("RoHS"), Column(Order = 20)]
        public string RoHS { get; set; }

        [Comment("备注"), Column(Order = 21)]
        public string Remark { get; set; }

        [Comment("已打印"), Column(Order = 22)]
        public bool IsPrinted { get; set; }
    }
}
