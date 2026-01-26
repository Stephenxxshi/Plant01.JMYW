using System.Windows.Controls;

using Plant01.Frameworks.Utilities;
using Plant01.UI.Kits.Dialog;
using Plant01.WCS.Cores;
using Plant01.WCS.Cores.Drivers.Data;

namespace Plant01.WCS.Views
{
    public partial class DashboardPage : Page
    {
        #region  默认
        public DashboardPage()
        {
            InitializeComponent();

            InitializeEvent();

            InitializeData();
        }

        #region 初始事件
        /// <summary>
        /// 初始事件
        /// </summary>
        private void InitializeEvent()
        {
            // 日志
            Instances.Logs.CollectionChanged += (sender, e) =>
            {
                if (e.NewItems == null)
                {
                    return;
                }

                // 在调用线程直接记录日志（避免占用UI线程进行IO操作）
                foreach (var item in e.NewItems)
                {
                    LogUtility.LogInformation($"{item}");
                }

                // 异步更新UI，避免阻塞后台线程
                Dispatcher.InvokeAsync(() =>
                {
                    if (cbIsAutoScrollToEnd.IsChecked == true && tbLog.LineCount >= 300)
                    {
                        tbLog.Clear();
                    }
                    foreach (var item in e.NewItems)
                    {
                        tbLog.AppendText($"[ {DateTime.Now:yyyy-MM-dd HH:mm:ss} ] => {item}{Environment.NewLine}");
                    }
                    if (cbIsAutoScrollToEnd.IsChecked == true)
                    {
                        tbLog.ScrollToEnd();
                    }
                });
            };
        }
        #endregion

        #region 初始数据
        /// <summary>
        /// 初始数据
        /// </summary>
        private void InitializeData()
        {
            PackingLine.ItemsSource = Instances.Grippers.Select(m => m.Data);
            SortingLine.ItemsSource = Instances.Stackers.Select(m => m.Data);
        }
        #endregion

        #endregion

        #region 允许出库
        /// <summary>
        /// 允许出库
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void ManualDelivery(object sender, System.Windows.RoutedEventArgs e)
        {
            if (sender is not Button btn)
            {
                return;
            }

            if (btn.DataContext is not GripperData data)
            {
                return;
            }

            var udid = data.UDID;
            if (DialogBox.Confirm($"[ {udid} ] 是否允许出库？") != System.Windows.MessageBoxResult.Yes)
            {
                return;
            }

            var device = Instances.Grippers.SingleOrDefault(m => m.Data.UDID == udid);

            // 组盘成功
            await device.WriteX09SuccessAsync();

            // 条码确认
            await device.WriteX09CodeConfirmAsync();

            DialogBox.Success($"[ {udid} ] 出站指令已写入");
        }
        #endregion
    }
}
