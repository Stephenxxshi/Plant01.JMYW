using System.ComponentModel.DataAnnotations.Schema;

using Microsoft.EntityFrameworkCore;

namespace Plant01.WCS.Cores.Contexts.Tables
{
    [Table("sorting_device")]
    [Comment("分拣线-设备")]
    [Index(nameof(LineCode), IsUnique = true)]
    public class SortingDeviceTable : ExtendFields
    {
        public SortingBatteryModelTable L1BatteryModel { get; protected set; }
        public SortingBatteryModelTable L2BatteryModel { get; protected set; }

        [Comment("设备IP"), Column(Order = 1)]
        public string IpAddress { get; set; }

        [Comment("设备端口"), Column(Order = 2)]
        public ushort Port { get; set; }

        [Comment("L1电芯类型"), Column(Order = 3)]
        public int L1BatteryModelId { get; set; }

        [Comment("L2电芯类型"), Column(Order = 4)]
        public int L2BatteryModelId { get; set; }
    }
}