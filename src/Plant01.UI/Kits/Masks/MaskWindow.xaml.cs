using System.Windows;
using System.Windows.Input;

using Plant01.UI.Kits.Extensions;

namespace Plant01.UI.Kits.Masks
{
    public partial class MaskWindow : Window
    {
        #region 默认
        private MaskWindow()
        {
            InitializeComponent();

            MaxWidth = SystemParameters.WorkArea.Width;
            MaxHeight = SystemParameters.WorkArea.Height;

            Closed += WindowClosed;
        }

        public MaskWindow(object page, double height = 400, double width = 500) : this()
        {
            RefPage.Content = page;

            Height = height;

            Width = width;
        }
        #endregion

        #region 窗体

        #region 关闭
        /// <summary>
        /// 窗体关闭
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void WindowClosed(object? sender, EventArgs e)
        {
            Owner.HideWindowMask();
        }

        /// <summary>
        /// 确定
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void OK()
        {
            DialogResult = true;
        }

        /// <summary>
        /// 关闭
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void Cancel(object sender, RoutedEventArgs e)
        {
            //var result = DialogBox.Confirm("是否确认关闭？");
            //if (result == MessageBoxResult.Yes)
            //{
            DialogResult = false;
            //}
        }
        #endregion

        #region 拖动
        /// <summary>
        /// 拖动
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void WindowDragMove(object sender, MouseEventArgs e)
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

        #endregion
    }
}