using System.Windows;
using System.Windows.Controls;

using Microsoft.EntityFrameworkCore;

using Plant01.UI.Kits.Dialog;
using Plant01.WCS.Cores;
using Plant01.WCS.Cores.Forms.Entities;

namespace Plant01.WCS.Views.ShippingMark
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
                var query = dbContext.ShippingMark
                    .OrderByDescending(e => e.Id)
                    .Select(m => new ShippingMarkEntity
                    {
                        Id = m.Id,
                        LineCode = m.LineCode,
                        Location = m.Location,
                        ContainerCode = m.ContainerCode,
                        BoxNumber = m.BoxNumber,
                        GroupNumber = m.GroupNumber,
                        OrderNumber = m.OrderNumber,
                        MaterialCode = m.MaterialCode,
                        Customer = m.Customer,
                        Supplier = m.Supplier,
                        ProductModel = m.ProductModel,
                        ProductName_1 = m.ProductName_1,
                        ProductName_2 = m.ProductName_2,
                        ProductName_3 = m.ProductName_3,
                        ProductionDate = m.ProductionDate,
                        BatchQuantity = m.BatchQuantity,
                        PackingQuantity = m.PackingQuantity,
                        Level = m.Level,
                        Voltage = m.Voltage,
                        Resistance = m.Resistance,
                        Capacity = m.Capacity,
                        RoHS = m.RoHS,
                        Remark = m.Remark,
                        IsPrinted = m.IsPrinted,
                        UpdatedAt = m.UpdatedAt,
                        CreatedAt = m.CreatedAt
                    });

                #region 搜索条件
                var lineCode = ((ComboBoxItem)cbLineCode.SelectedItem).Tag.ToString();
                if (!string.IsNullOrWhiteSpace(lineCode))
                {
                    query = query.Where(m => m.LineCode == lineCode);
                }
                if (!string.IsNullOrWhiteSpace(tbBoxNumber.Text))
                {
                    query = query.Where(m => m.BoxNumber.IndexOf(tbBoxNumber.Text) > -1);
                }
                if (!string.IsNullOrWhiteSpace(tbOrderNumber.Text))
                {
                    query = query.Where(m => m.OrderNumber == tbOrderNumber.Text);
                }
                #endregion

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

        #region 补打
        /// <summary>
        /// 补打
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Reprint(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn)
            {
                return;
            }

            if (btn.DataContext is not ShippingMarkEntity entity)
            {
                return;
            }

            if (DialogBox.Confirm($"确认补打 [{entity.BoxNumber}] 箱唛吗?") != MessageBoxResult.Yes)
            {
                return;
            }

            Dispatcher.InvokeAsync(async () =>
            {
                var dbContext = await Instances.GetDbContextAsync();

                await dbContext.ShippingMark.Where(m => m.Id == entity.Id)
                                           .ExecuteUpdateAsync(s => s.SetProperty(p => p.IsPrinted, false));

                DialogBox.Success("操作成功，等待打印");

                QueryHandler(sender, e);
            });
        }
        #endregion
    }
}
