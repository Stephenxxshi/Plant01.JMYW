using System.Windows;
using System.Windows.Controls;

using Microsoft.EntityFrameworkCore;

using Plant01.UI.Kits.Dialog;
using Plant01.UI.Kits.Extensions;
using Plant01.WCS.Cores;
using Plant01.WCS.Cores.Forms.Entities;

namespace Plant01.WCS.Views.ShippingMarkTemplate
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
                DataGridBox.Height = ActualHeight - 63;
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
        private void QueryHandler(object sender, EventArgs e)
        {
            Dispatcher.InvokeAsync(GetData);
        }
        #endregion

        #region 查询
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private async Task GetData()
        {
            try
            {
                var dbContext = await Instances.GetDbContextAsync();
                var query = dbContext.ShippingMarkTemplate
                    .OrderBy(m => m.Id)
                    .ThenBy(m => m.Location)
                    .Select(m => new ShippingMarkTemplateEntity
                    {
                        Id = m.Id,
                        LineCode = m.LineCode,
                        Location = m.Location,
                        OrderNumber = m.OrderNumber,
                        MaterialCode = m.MaterialCode,
                        Customer = m.Customer,
                        Supplier = m.Supplier,
                        ProductModel = m.ProductModel,
                        ProductName_1 = m.ProductName_1,
                        ProductName_2 = m.ProductName_2,
                        ProductName_3 = m.ProductName_3,
                        BatchQuantity = m.BatchQuantity,
                        Level = m.Level,
                        Voltage = m.Voltage,
                        Resistance = m.Resistance,
                        Capacity = m.Capacity,
                        RoHS = m.RoHS,
                        Remark = m.Remark,
                        TemplatePath = m.TemplatePath,
                        UpdatedAt = m.UpdatedAt,
                        CreatedAt = m.CreatedAt
                    });

                #region 搜索条件
                if (!string.IsNullOrWhiteSpace(tbDeviceNo.Text))
                {
                    query = query.Where(m => m.DeviceNo == tbDeviceNo.Text);
                }
                #endregion

                DataGridBox.ItemsSource = await query.ToArrayAsync();
            }
            catch (Exception ex)
            {
                DialogBox.Error(ex.Message);
            }
        }
        #endregion

        #region 编辑
        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Update(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn)
            {
                return;
            }

            var mainWindow = ((DependencyObject)sender).FindParent<MainWindow>();
            var subWindow = new UpdateWindow(btn.DataContext as ShippingMarkTemplateEntity);
            if (subWindow.ShowWindowMask(mainWindow) == false)
            {
                return;
            }
            QueryHandler(sender, e);
        }
        #endregion
    }
}
