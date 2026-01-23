using System.Windows;
using System.Windows.Controls;

using Microsoft.EntityFrameworkCore;

using Plant01.UI.Kits.Dialog;
using Plant01.UI.Kits.Extensions;
using Plant01.WCS.Cores;

namespace Plant01.WCS.Views.SortingBatteryModel
{
    public partial class DefaultPage : Page
    {
        #region 默认
        public DefaultPage()
        {
            InitializeComponent();

            InitializeEvent();
        }

        #region 初始事件
        /// <summary>
        /// 初始事件
        /// </summary>
        private void InitializeEvent()
        {
            SizeChanged += (s, e) =>
            {
                DataGridBox.Height = ActualHeight - 105;
            };
        }

        /// <summary>
        /// 数据加载
        /// </summary>
        /// <param name="e"></param>
        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);

            QueryHandler(null, e);
        }
        #endregion

        #endregion

        #region 搜索
        /// <summary>
        /// 搜索
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Search(object sender, RoutedEventArgs e)
        {
            var currentPage = ucPager.CurrentPage = 1;
            var pageSizes = ucPager.PageSizes;
            Dispatcher.InvokeAsync(() => GetData((int)currentPage, (int)pageSizes));
        }

        /// <summary>
        /// 搜索
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void QueryHandler(object sender, EventArgs e)
        {
            var currentPage = ucPager.CurrentPage;
            var pageSizes = ucPager.PageSizes;
            Dispatcher.InvokeAsync(() => GetData((int)currentPage, (int)pageSizes));
        }
        #endregion

        #region 查询
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private async Task GetData(int page = 1, int pageSize = 30)
        {
            try
            {
                var dbContext = await Instances.GetDbContextAsync();
                var query = dbContext.SortingDevice
                    .Include(e => e.L1BatteryModel)
                    .Include(e => e.L2BatteryModel)
                    .OrderBy(e => e.Id)
                    .Select(m => new
                    {
                        m.Id,
                        m.SiteCode,
                        m.LineCode,
                        m.DeviceNo,
                        m.L1BatteryModelId,
                        L1ProductModel = m.L1BatteryModel.ProductModel,
                        m.L2BatteryModelId,
                        L2ProductModel = m.L2BatteryModel.ProductModel,
                        m.UpdatedAt,
                        m.CreatedAt
                    });

                var totalCount = await query.CountAsync();

                var entities = await query.Skip((page - 1) * pageSize).Take(pageSize).ToArrayAsync();

                DataGridBox.ItemsSource = entities;
                ucPager.TotalCount = (uint)totalCount;

            }
            catch (Exception ex)
            {
                DialogBox.Error(ex.Message);
            }
        }
        #endregion

        private void Add(object sender, RoutedEventArgs e)
        {
            var mainWindow = ((DependencyObject)sender).FindParent<MainWindow>();
            var subWindow = new AddWindow();
            subWindow.ShowWindowMask(mainWindow);
        }

        private void Update(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn)
            {
                return;
            }

            var data = btn.DataContext as dynamic;

            var mainWindow = ((DependencyObject)sender).FindParent<MainWindow>();
            var subWindow = new UpdateWindow(data.L1BatteryModelId, data.L2BatteryModelId);
            if (subWindow.ShowWindowMask(mainWindow) == false)
            {
                return;
            }
            QueryHandler(sender, e);
        }
    }
}
