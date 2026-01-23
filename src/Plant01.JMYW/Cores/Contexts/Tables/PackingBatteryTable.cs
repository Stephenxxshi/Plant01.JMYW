using System.ComponentModel.DataAnnotations.Schema;

using Microsoft.EntityFrameworkCore;

namespace Plant01.WCS.Cores.Contexts.Tables
{
    [Table("packing_battery")]
    [Comment("打包线-电芯")]
    [Index(nameof(Identification), IsUnique = true)]
    [Index(nameof(ContainerCode))]
    [Index(nameof(PalletCode))]
    public class PackingBatteryTable : ExtendFields
    {
        [Comment("线位"), Column(Order = 1)]
        public short Location { get; set; }

        [Comment("电芯类型"), Column(Order = 2)]
        public string ProductType { get; set; }

        [Comment("料框号"), Column(Order = 3)]
        public string PalletCode { get; set; }

        [Comment("托盘码"), Column(Order = 4)]
        public string? ContainerCode { get; set; }

        [Comment("电池识别号"), Column(Order = 5)]
        public string Identification { get; set; }

        [Comment("原始槽位"), Column(Order = 6)]
        public short OriginalSolt { get; set; }

        [Comment("料框槽位"), Column(Order = 7)]
        public short InitialSlot { get; set; }

        [Comment("中转槽位"), Column(Order = 8)]
        public short? TransferSlot { get; set; }

        [Comment("托盘槽位"), Column(Order = 9)]
        public short? FinalSlot { get; set; }

        [Comment("托盘层"), Column(Order = 10)]
        public short? FinalLayer { get; set; }

        [Comment("打包结果"), Column(Order = 11)]
        public string? PackResult { get; set; }
    }
}