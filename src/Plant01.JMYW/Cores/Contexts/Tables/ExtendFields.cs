using System.ComponentModel.DataAnnotations.Schema;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Plant01.WCS.Cores.Contexts.Tables
{
    /// <summary>
    /// 公用字段
    /// </summary>
    public class ExtendFields : CommonFields
    {
        [Comment("工厂代码"), Column(Order = 0)]
        public string SiteCode { get; set; }

        [Comment("产线编号"), Column(Order = 0)]
        public string LineCode { get; set; }

        [Comment("设备编号"), Column(Order = 0)]
        public string DeviceNo { get; set; }
    }
}
