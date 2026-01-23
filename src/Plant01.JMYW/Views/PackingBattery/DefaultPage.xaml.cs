using System.Windows;
using System.Windows.Controls;

using Microsoft.EntityFrameworkCore;

using Plant01.UI.Kits.Dialog;
using Plant01.WCS.Cores;
using Plant01.WCS.Cores.Forms.Entities;

namespace Plant01.WCS.Views.PackingBattery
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
                var query = dbContext.PackingBattery
                    .OrderByDescending(e => e.Id)
                    .Select(m => new BatteryEntity
                    {
                        Id = m.Id,
                        SiteCode = m.SiteCode,
                        LineCode = m.LineCode,
                        DeviceNo = m.DeviceNo,
                        ProductType = m.ProductType,
                        Location = m.Location,
                        PalletCode = m.PalletCode,
                        ContainerCode = m.ContainerCode,
                        Identification = m.Identification,
                        OriginalSolt = m.OriginalSolt,
                        InitialSlot = m.InitialSlot,
                        TransferSlot = m.TransferSlot,
                        FinalSlot = m.FinalSlot,
                        FinalLayer = m.FinalLayer,
                        PackResult = m.PackResult,
                        UpdatedAt = m.UpdatedAt,
                        CreatedAt = m.CreatedAt
                    });

                #region 搜索条件

                var lineCode = ((ComboBoxItem)cbLineCode.SelectedItem).Tag.ToString();
                if (!string.IsNullOrWhiteSpace(lineCode))
                {
                    query = query.Where(m => m.LineCode == lineCode);
                }
                if (!string.IsNullOrWhiteSpace(tbPalletCode.Text))
                {
                    query = query.Where(m => m.PalletCode.IndexOf(tbPalletCode.Text) > -1);
                }
                if (!string.IsNullOrWhiteSpace(tbContainerCode.Text))
                {
                    query = query.Where(m => m.ContainerCode.IndexOf(tbContainerCode.Text) > -1);
                }
                if (!string.IsNullOrWhiteSpace(tbIdentification.Text))
                {
                    query = query.Where(m => m.Identification.IndexOf(tbIdentification.Text) > -1);
                }
                query = ((ComboBoxItem)cbBatteryPos.SelectedItem).Tag.ToString() switch
                {
                    "20" => query.Where(m => m.Location == 20).Where(m => m.TransferSlot == null).Where(m => m.FinalSlot == null),
                    "24" => query.Where(m => m.Location == 24).Where(m => m.TransferSlot == null).Where(m => m.FinalSlot == null),
                    "3" => query.Where(m => m.TransferSlot != null).Where(m => m.FinalSlot == null),
                    "9" => query.Where(m => m.FinalSlot != null),
                    _ => query
                };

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

        #region 删除
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Delete(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn || btn.DataContext is not BatteryEntity entity)
            {
                return;
            }

            Dispatcher.InvokeAsync(async () =>
            {
                if (DialogBox.Confirm($"电芯 [ {entity.Identification} ] 删除后无法恢复，是否确认删除？") == MessageBoxResult.Yes)
                {
                    var dbContext = await Instances.GetDbContextAsync();

                    await dbContext.PackingBattery.Where(m => m.Id == entity.Id).ExecuteDeleteAsync();

                    DialogBox.Success("删除成功，请确认电芯已被拿走");

                    QueryHandler(sender, e);
                }
            });
        }
        #endregion
    }
}
