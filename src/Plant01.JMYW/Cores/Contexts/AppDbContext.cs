using Microsoft.EntityFrameworkCore;

using Plant01.WCS.Cores.Contexts.Tables;

namespace Plant01.WCS.Cores.Contexts;

/// <summary>
/// 数据源
/// </summary>
public class AppDbContext : DbContext
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="options"></param>
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        ;
    }

    public DbSet<PackingDeviceTable> PackingDevice { get; private set; }
    public DbSet<PackingBatteryTable> PackingBattery { get; private set; }


    public DbSet<SortingDeviceTable> SortingDevice { get; private set; }
    public DbSet<SortingBatteryTable> SortingBattery { get; private set; }
    public DbSet<SortingBatteryModelTable> SortingBatteryModel { get; private set; }

    public DbSet<ShippingMarkTable> ShippingMark { get; private set; }
    public DbSet<ShippingMarkTemplateTable> ShippingMarkTemplate { get; private set; }


    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<PackingDeviceTable>().HasData([
            new(){ Id = 1, SiteCode = "12J", LineCode = "12J-CPBZ-121", ProductType = "M11", MaterialBoxRow = 2, MaterialBoxColumn = 16, PalletRowCount = 3, PalletColumnCount = 15, Lay = 1, DeviceNo = "EVEDL12ZDDB01", IpAddress = "192.169.0.182", Port = 102, LowerLeft = false, Clockwise = true },
            new(){ Id = 2, SiteCode = "12J", LineCode = "12J-CPBZ-122", ProductType = "M11", MaterialBoxRow = 2, MaterialBoxColumn = 16, PalletRowCount = 3, PalletColumnCount = 15, Lay = 1, DeviceNo = "EVEDL12ZDDB02",IpAddress = "192.169.0.162", Port = 102, LowerLeft = true, Clockwise = true },
            new(){ Id = 3, SiteCode = "12J", LineCode = "12J-CPBZ-123", ProductType = "LF234", MaterialBoxRow = 2, MaterialBoxColumn = 16, PalletRowCount = 3, PalletColumnCount = 15, Lay = 6, DeviceNo = "EVEDL12ZDDB03", IpAddress = "192.169.0.142", Port = 102, LowerLeft = false, Clockwise = true },
            new(){ Id = 4, SiteCode = "12J", LineCode = "12J-CPBZ-124", ProductType = "A33", MaterialBoxRow = 3, MaterialBoxColumn = 8, PalletRowCount = 4, PalletColumnCount = 8, Lay = 5, DeviceNo = "EVEDL12ZDDB04",   IpAddress = "192.169.0.122", Port = 102, LowerLeft = true, Clockwise = false },
            new(){ Id = 5, SiteCode = "12J", LineCode = "12J-CPBZ-125", ProductType = "M32", MaterialBoxRow = 2, MaterialBoxColumn = 16, PalletRowCount = 3, PalletColumnCount = 15, DeviceNo = "EVEDL12ZDDB05", IpAddress = "192.169.0.102", Port = 102, LowerLeft = false, Clockwise = true },
        ]);

        builder.Entity<SortingBatteryModelTable>().HasData([
            new(){ Id = 1, IdentityCode = "83", ProductModel = "M11" },
            new(){ Id = 2, IdentityCode = "91", ProductModel = "M21" },
            new(){ Id = 3, IdentityCode = "18", ProductModel = "M32" },
        ]);

        builder.Entity<SortingDeviceTable>().HasData([
            new(){ Id = 1, SiteCode = "12J", LineCode = "12J-CPBZ-126", DeviceNo = "EVEDL12ZDDB06", IpAddress = "192.169.0.182", Port = 102, L1BatteryModelId = 1, L2BatteryModelId = 2 }
        ]);

        builder.Entity<ShippingMarkTemplateTable>().HasData([
            new(){ Id = 1, LineCode = "12J-CPBZ-121", Location = 9, IpAddress = "192.169.0.194", Port = 9100, OrderNumber = "N/A" },
            new(){ Id = 2, LineCode = "12J-CPBZ-122", Location = 9, IpAddress = "192.169.0.174", Port = 9100, OrderNumber = "N/A" },
            new(){ Id = 3, LineCode = "12J-CPBZ-123", Location = 9, IpAddress = "192.169.0.154", Port = 9100, OrderNumber = "N/A" },
            new(){ Id = 4, LineCode = "12J-CPBZ-124", Location = 9, IpAddress = "192.169.0.134", Port = 9100, OrderNumber = "N/A" },
            new(){ Id = 5, LineCode = "12J-CPBZ-125", Location = 9, IpAddress = "192.169.0.114", Port = 9100, OrderNumber = "N/A" },
            new(){ Id = 6, LineCode = "12J-CPBZ-126", Location = 1, IpAddress = "192.169.0.214", Port = 9100, OrderNumber = "N/A" },
            new(){ Id = 7, LineCode = "12J-CPBZ-126", Location = 2, IpAddress = "192.169.0.234", Port = 9100, OrderNumber = "N/A" }
        ]);

        base.OnModelCreating(builder);
    }
}