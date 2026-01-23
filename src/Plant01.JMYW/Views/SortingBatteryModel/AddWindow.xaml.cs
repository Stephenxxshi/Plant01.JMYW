using System.Windows;

using Microsoft.EntityFrameworkCore;

using Plant01.UI.Kits.Dialog;
using Plant01.UI.Kits.Extensions;
using Plant01.WCS.Cores;
using Plant01.WCS.Cores.Contexts.Tables;

namespace Plant01.WCS.Views.SortingBatteryModel
{
    public partial class AddWindow : Window
    {
        #region 默认
        public AddWindow()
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
            Loaded += (sender, e) =>
            {
                MaxWidth = SystemParameters.WorkArea.Width;
                MaxHeight = SystemParameters.WorkArea.Height;
            };

            Closed += (sender, e) =>
            {
                Owner.HideWindowMask();
            };
        }
        #endregion

        #endregion

        #region 用户关闭
        /// <summary>
        /// 用户关闭
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void Cancel(object sender, RoutedEventArgs e)
        {
            Close();
        }
        #endregion

        #region 处理
        /// <summary>
        /// 处理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Handler(object sender, RoutedEventArgs e)
        {
            if (DialogBox.Confirm("确认提交吗?") != MessageBoxResult.Yes)
            {
                return;
            }

            var identityCode = tbIdentityCode.Text.Trim();
            if (string.IsNullOrWhiteSpace(identityCode))
            {
                DialogBox.Error("电芯刻码必填");
                return;
            }
            var productModel = tbProductModel.Text.Trim();
            if (string.IsNullOrWhiteSpace(productModel))
            {
                DialogBox.Error("产品型号必填");
                return;
            }

            Dispatcher.Invoke(async () =>
            {
                try
                {
                    var dbContext = await Instances.GetDbContextAsync();
                    if (await dbContext.SortingBatteryModel.AnyAsync(m => m.IdentityCode == identityCode))
                    {
                        DialogBox.Error("电芯刻码已存在");
                        return;
                    }

                    await dbContext.SortingBatteryModel.AddAsync(new SortingBatteryModelTable
                    {
                        IdentityCode = identityCode,
                        ProductModel = productModel
                    });
                    await dbContext.SaveChangesAsync();

                    var batteryModels = await dbContext.SortingBatteryModel.Select(m => new ComboBoxSets
                    {
                        Text = $"[ {m.IdentityCode} ] {m.ProductModel}",
                        Value = m.Id
                    }).ToArrayAsync();

                    Instances.SortingBatteryModels.Clear();
                    Instances.SortingBatteryModels.AddRange(batteryModels);


                    DialogBox.Success("修改成功");
                    DialogResult = true;
                }
                catch (Exception ex)
                {
                    DialogBox.Error(ex.Message);
                }
            });
        }
        #endregion
    }
}
