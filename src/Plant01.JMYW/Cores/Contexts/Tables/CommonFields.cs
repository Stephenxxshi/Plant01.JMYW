using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Plant01.WCS.Cores.Contexts.Tables
{
    /// <summary>
    /// 公用字段
    /// </summary>
    public class CommonFields
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Comment("主键"), Column(Order = 0)]
        public int Id { get; set; }

        [Comment("更新时间"), Column(TypeName = "timestamp", Order = 98)]
        public DateTime? UpdatedAt { get; set; }

        [Comment("创建时间"), Column(TypeName = "timestamp", Order = 99)]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Timestamp]
        public uint Version { get; set; }
    }
}
