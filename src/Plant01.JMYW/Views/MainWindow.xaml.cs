using System.Windows;
using System.Windows.Controls;

using Microsoft.EntityFrameworkCore;

using Plant01.Frameworks.Utilities;
using Plant01.UI.Kits.Dialog;
using Plant01.UI.Kits.Extensions;
using Plant01.WCS.Cores;
using Plant01.WCS.Cores.Drivers;
using Plant01.WCS.Cores.Jobs;

namespace Plant01.WCS.Views
{
    public partial class MainWindow : Window
    {
        #region 默认
        /// <summary>
        /// 默认
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            Instances.Logs.Add("系统启动...");
            // 初始事件
            InitializeEvent();
        }
        #endregion

        #region 窗体

        #region 最小化
        /// <summary>
        /// 最小化
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void WindowMinimized(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }
        #endregion

        #region 关闭
        /// <summary>
        /// 关闭
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void WindowClose(object sender, RoutedEventArgs e)
        {
            var result = DialogBox.Confirm("是否确认关闭系统？");
            if (result == MessageBoxResult.Yes)
            {
                Close();
            }
        }
        #endregion

        #endregion

        #region 菜单
        /// <summary>
        /// 已打开的菜单
        /// </summary>
        private static readonly List<TabItem> tabItems = [];

        #region 选择
        /// <summary>
        /// 选择
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MenuItemClick(object sender, RoutedEventArgs e)
        {
            var item = (MenuItem)e.Source;
            if (item == null)
                return;

            TabItem? tabItem = tabItems.FirstOrDefault(m => m.Header == item.Header);
            if (tabItem != null)
            {
                TabNav.SelectedItem = tabItem;
                return;
            }
            object pageContent = item.Uid switch
            {
                "PackingBattery" => new PackingBattery.DefaultPage(),
                "SortingBattery" => new SortingBattery.DefaultPage(),
                "ShippingMark" => new ShippingMark.DefaultPage(),
                "SortingBatteryModel" => new SortingBatteryModel.DefaultPage(),
                "ShippingMarkTemplate" => new ShippingMarkTemplate.DefaultPage(),
                _ => null
            };

            if (pageContent == null)
            {
                return;
            }

            tabItem = new TabItem
            {
                Header = item.Header,
                Content = new Frame
                {
                    Content = pageContent
                }
            };
            TabNav.Items.Add(tabItem);
            tabItems.Add(tabItem);
            TabNav.SelectedItem = tabItem;
        }
        #endregion

        #region 关闭
        /// <summary>
        /// 关闭
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TabItemClose(object sender, RoutedEventArgs e)
        {
            var target = (DependencyObject)sender;
            var m_Parent = target.FindParent<TabItem>();
            if (m_Parent == null)
                return;

            tabItems.Remove(m_Parent);
            TabNav.Items.Remove(m_Parent);
        }
        #endregion

        #endregion

        #region 初始事件
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="e"></param>
        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);

            MaxWidth = SystemParameters.WorkArea.Width;
            MaxHeight = SystemParameters.WorkArea.Height;
        }
        /// <summary>
        /// 初始事件
        /// </summary>
        private void InitializeEvent()
        {
            Loaded += async (s, e) =>
            {
                // 在启动时进行时间/防篡改检查，决定是否允许某些功能运行
                try
                {
                    Instances.IsFeatureAllowed = await Plant01.WCS.Cores.Helpers.TimeGuard.CheckAsync();
                    if (!Instances.IsFeatureAllowed)
                    {
                        Instances.Logs.Add("[TimeGuard] 功能因时间限制被禁用");
                    }
                }
                catch (Exception ex)
                {
                    LogUtility.LogError(ex, "MainWindow.TimeGuard");
                    Instances.Logs.Add("[TimeGuard] 时间检查失败，默认禁用部分功能");
                    Instances.IsFeatureAllowed = false;
                }

                await SetJob();
                // 默认页面
                DefaultFrame.Content = new DashboardPage();
            };
            Closing += async (s, e) =>
            {
                await QuartzUtility.ShutdownAsync();
            };
        }
        #endregion

        #region 设置任务
        /// <summary>
        /// 忽略的设备号
        /// </summary>
        /// <summary>
        /// 设置任务
        /// </summary>
        /// <returns></returns>
        private static async Task SetJob()
        {
            // 启动
            await QuartzUtility.StartAsync();

            var dbContent = await Instances.GetDbContextAsync();

            #region 电芯类型
            var batteryModels = await dbContent.SortingBatteryModel.Select(m => new ComboBoxSets
            {
                Text = $"[ {m.IdentityCode} ] {m.ProductModel}",
                Value = m.Id
            }).ToArrayAsync();

            Instances.SortingBatteryModels.AddRange(batteryModels);
            #endregion

            #region 打包线
            var packings = await dbContent.PackingDevice.Select(m => new
            {
                m.Id,
                m.LineCode,
                m.IpAddress,
                m.Port
            }).OrderBy(m => m.Id).ToArrayAsync();

            foreach (var packing in packings)
            {
                var plc = new Yaskawa(packing.LineCode, packing.IpAddress, packing.Port);

                // 读取与心跳
                await QuartzUtility.AddWithCron<PackingReadDataJob>("PackingReadDataJob", "0/1 * * * * ? *", ("Data", plc));
                await QuartzUtility.AddWithCron<PackingWriteHeartBeatJob>("PackingWriteHeartBeatJob", "0/1 * * * * ? *", ("Data", plc));

                // 电芯入箱
                await QuartzUtility.AddWithCron<PackingX20LineJob>("PackingX20LineJob", "0/5 * * * * ? *", ("Data", plc));
                await QuartzUtility.AddWithCron<PackingX24LineJob>("PackingX24LineJob", "0/5 * * * * ? *", ("Data", plc));
                await QuartzUtility.AddWithCron<PackingX09LineJob>("PackingX09LineJob", "0/5 * * * * ? *", ("Data", plc));

                // 抓取打包
                await QuartzUtility.AddWithCron<PackingGrabJob>("PackingGrabJob", "0/1 * * * * ? *", ("Data", plc));

                // 打印
                await QuartzUtility.AddWithCron<PackingPrintJob>("PackingPrintJob", "0/5 * * * * ? *", ("Data", plc));

                Instances.Grippers.Add(plc);
            }
            #endregion

            #region 分拣线
            var sortings = await dbContent.SortingDevice.Select(m => new
            {
                m.Id,
                m.LineCode,
                m.IpAddress,
                m.Port
            }).OrderBy(m => m.Id).ToArrayAsync();

            foreach (var sorting in sortings)
            {
                var plc = new Stacker(sorting.LineCode, sorting.IpAddress, sorting.Port);
                // 读取与心跳
                await QuartzUtility.AddWithCron<SortingReadDataJob>("SortingReadDataJob", "0/1 * * * * ? *", ("Data", plc));
                await QuartzUtility.AddWithCron<SortingWriteHeartBeatJob>("SortingWriteHeartBeatJob", "0/1 * * * * ? *", ("Data", plc));

                // 分拣指令
                await QuartzUtility.AddWithCron<SortingRouteJob>("SortingRouteJob", "0/2 * * * * ? *", ("Data", plc));

                await QuartzUtility.AddWithCron<SortingL1StackJob>("SortingL1StackJob", "0/2 * * * * ? *", ("Data", plc));
                await QuartzUtility.AddWithCron<SortingL2StackJob>("SortingL2StackJob", "0/2 * * * * ? *", ("Data", plc));

                await QuartzUtility.AddWithCron<SortingL1DeliveryJob>("SortingL1DeliveryJob", "0/5 * * * * ? *", ("Data", plc));
                await QuartzUtility.AddWithCron<SortingL2DeliveryJob>("SortingL2DeliveryJob", "0/5 * * * * ? *", ("Data", plc));

                await QuartzUtility.AddWithCron<SortingMarkPrintJob>("SortingMarkPrintJob", "0/5 * * * * ? *", ("Data", plc));

                Instances.Stackers.Add(plc);
            }

            #endregion

            await QuartzUtility.AddWithCron<DbHistoricalClearJob>("DbHistoricalClearJob", "0 0 9 * * ? *");
        }
        #endregion
    }
}