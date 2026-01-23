using System.Windows;

using Microsoft.EntityFrameworkCore;

using Plant01.UI.Kits.Dialog;
using Plant01.UI.Kits.Extensions;
using Plant01.WCS.Cores;

namespace Plant01.WCS.Views.SortingBatteryModel
{
    public partial class UpdateWindow : Window
    {
        #region 默认
        private UpdateWindow()
        {
            InitializeComponent();
            InitializeEvent();
        }

        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="entity"></param>
        public UpdateWindow(int l1BatteryModelId, int l2BatteryModelId) : this()
        {
            cbL1BatteryModelId.ItemsSource = Instances.SortingBatteryModels;
            cbL2BatteryModelId.ItemsSource = Instances.SortingBatteryModels;

            cbL1BatteryModelId.SelectedValue = l1BatteryModelId;
            cbL2BatteryModelId.SelectedValue = l2BatteryModelId;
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

        #region 更新
        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Handler(object sender, RoutedEventArgs e)
        {
            if (DialogBox.Confirm("确认修改吗?") != MessageBoxResult.Yes)
            {
                return;
            }

            Dispatcher.Invoke(async () =>
            {
                try
                {
                    var dbContext = await Instances.GetDbContextAsync();

                    var l1BatteryModelId = (int)cbL1BatteryModelId.SelectedValue;
                    var l2BatteryModelId = (int)cbL2BatteryModelId.SelectedValue;

                    await dbContext.SortingDevice.ExecuteUpdateAsync(e => e.SetProperty(p => p.L1BatteryModelId, l1BatteryModelId)
                                                                           .SetProperty(p => p.L2BatteryModelId, l2BatteryModelId)
                                                                           .SetProperty(p => p.UpdatedAt, DateTime.Now));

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
