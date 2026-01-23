using System.ComponentModel.DataAnnotations.Schema;

using Microsoft.EntityFrameworkCore;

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

        [Comment("设备IP"), Column(Order = 2)]
        public string IpAddress { get; set; }

        [Comment("设备端口"), Column(Order = 3)]
        public ushort Port { get; set; }

        [Comment("首抓位置"), Column(Order = 4)]
        public bool LowerLeft { get; set; }

        [Comment("正时针旋转"), Column(Order = 5)]
        public bool Clockwise { get; set; }
    }
}