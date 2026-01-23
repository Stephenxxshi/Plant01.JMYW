using System.ComponentModel.DataAnnotations.Schema;

using Microsoft.EntityFrameworkCore;

namespace Plant01.WCS.Cores.Contexts.Tables
{
    [Table("sorting_battery_model")]
    [Comment("分拣线-电芯型号")]
    [Index(nameof(IdentityCode), IsUnique = true)]
    public class SortingBatteryModelTable : CommonFields
    {
        [Comment("电芯刻码"), Column(Order = 1)]
        public string IdentityCode { get; set; }

        [Comment("产品型号"), Column(Order = 2)]
        public string ProductModel { get; set; }
    }
}