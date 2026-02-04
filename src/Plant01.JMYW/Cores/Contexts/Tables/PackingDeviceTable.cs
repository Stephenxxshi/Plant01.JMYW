using Microsoft.EntityFrameworkCore;

using System.ComponentModel.DataAnnotations.Schema;

namespace Plant01.WCS.Cores.Contexts.Tables
{
    /// <summary>
    /// 打包线-设备 实体
    /// </summary>
    [Table("packing_device")]
    [Comment("打包线-设备")]
    [Index(nameof(LineCode), IsUnique = true)]
    public class PackingDeviceTable : ExtendFields
    {
        [Comment("产品类型"), Column(Order = 1)]
        public string ProductType { get; set; }

        [Comment("料框行数量"), Column(Order = 2)]
        public int MaterialBoxRow { get; set; }

        [Comment("料框列数量"), Column(Order = 3)]
        public int MaterialBoxColumn { get; set; }

        [Comment("托盘行数量"), Column(Order = 4)]
        public int PalletRowCount { get; set; }

        [Comment("托盘列数量"), Column(Order = 5)]
        public int PalletColumnCount { get; set; }

        [Comment("层数"),Column(Order =6)]
        public int Lay { get; set; }

        [Comment("设备IP"), Column(Order = 7)]
        public string IpAddress { get; set; }

        [Comment("设备端口"), Column(Order = 8)]
        public ushort Port { get; set; }

        [Comment("首抓位置"), Column(Order = 9)]
        public bool LowerLeft { get; set; }

        [Comment("正时针旋转"), Column(Order = 10)]
        public bool Clockwise { get; set; }
    }
}