using System.Windows;
using System.Windows.Input;

using Plant01.UI.Helpers;
using Plant01.UI.Kits.Dialog;

namespace Plant01.WCS.Views
{
    public partial class LicenseWindow : Window
    {
        #region 默认
        public LicenseWindow()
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
            tbLicenseStatus.Text = "软件未授权，请检查license文件！";
            tbSerialNumber.Text = LicensesHelper.SerialNumber;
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
            if (DialogBox.Confirm("确认关闭吗?") == MessageBoxResult.Yes)
            {
                Close();
            }
        }
        #endregion

        #region 拖动
        /// <summary>
        /// 拖动
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void WindowDragMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                if (WindowState == WindowState.Maximized)
                {
                    WindowState = WindowState.Normal;

                    Left = (MaxWidth - Width) / 2;

                    var pos = e.GetPosition(null);
                    var top = pos.Y - 30;
                    if (top < 0)
                    {
                        top = 0;
                    }
                    Top = top;
                }
                DragMove();
            }
        }
        #endregion

        #region 复制序列号
        /// <summary>
        /// 复制序列号
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnCopySerialNumber(object sender, MouseButtonEventArgs e)
        {
            Clipboard.SetText(tbSerialNumber.Text);
            DialogBox.Success("复制成功");
        }
        #endregion
    }
}
