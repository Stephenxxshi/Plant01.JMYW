using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

using Plant01.UI.Kits.Extensions;
using Plant01.WCS.Cores.Contexts;
using Plant01.WCS.Cores.Drivers;

using System.Collections.ObjectModel;
using System.Configuration;

namespace Plant01.WCS.Cores;

public static class Instances
{
    public static List<Yaskawa> Grippers { get; } = [];
    public static List<Stacker> Stackers { get; } = [];
    public static List<ComboBoxSets> SortingBatteryModels { get; } = [];
    public static ObservableCollection<string> Logs { get; } = [];

    /// <summary>
    /// 是否允许执行打包等功能（由启动时的时间检查决定）
    /// </summary>
    public static bool IsFeatureAllowed { get; set; } = true;

    /// <summary>
    /// 是否本地运行，模拟MES数据
    /// </summary>
    public static bool IsLocalRun
    {
        get
        {
            if (!bool.TryParse(ConfigurationManager.AppSettings["IsLocalRun"], out bool isLocalRun))
            {
                isLocalRun = false;
            }
            return isLocalRun;
        }
    }

    public static int RequiredPrintQty
    {
        get
        {
            if (!int.TryParse(ConfigurationManager.AppSettings["RequiredPrintQty"], out int requiredPrintQty))
            {
                requiredPrintQty = 1;
            }
            return requiredPrintQty;
        }
    }

    private static PooledDbContextFactory<AppDbContext>? _factory;
    private static bool _isDatabaseEnsured;

    #region 数据池
    /// <summary>
    /// 数据池
    /// </summary>
    /// <returns></returns>
    public static async Task<AppDbContext> GetDbContextAsync()
    {
        if (_factory == null)
        {
            var builder = new DbContextOptionsBuilder<AppDbContext>()
#if DEBUG
            .UseNpgsql("Host=127.0.0.1;Username=postgres;Password=papaya;Database=plant01_eve_wcs")
#else
            .UseNpgsql("Host=127.0.0.1;Username=postgres;Password=postgres;Database=plant01_wcs")
#endif
            .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);

            _factory = new PooledDbContextFactory<AppDbContext>(builder.Options);
        }

        var dbContext = await _factory.CreateDbContextAsync().ConfigureAwait(false);
#if DEBUG
        if (!_isDatabaseEnsured)
        {
            await dbContext.Database.EnsureCreatedAsync().ConfigureAwait(false);
            _isDatabaseEnsured = true;
        }
#endif
        return dbContext;
    }
    #endregion
}
