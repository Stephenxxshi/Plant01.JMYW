using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Plant01.UI.Kits.Extensions
{
    public static class WindowExtension
    {
        #region 搜索父级
        /// <summary>
        /// 搜索父级
        /// </summary>
        /// <param name="reference">依赖对象</param>
        /// <returns>TabControl</returns>
        public static T? FindParent<T>(this DependencyObject reference) where T : class
        {
            DependencyObject dObj = VisualTreeHelper.GetParent(reference);
            if (dObj == null)
                return default;
            if (dObj.GetType() == typeof(T))
                return dObj as T;
            else
                return dObj.FindParent<T>();
        }
        #endregion

        #region 窗体弹出
        /// <summary>
        /// 窗体弹出
        /// </summary>
        /// <param name="targetWindow">子窗体</param>
        /// <param name="parentWindow">父窗体</param>
        /// <returns></returns>
        public static bool? ShowWindowMask(this Window targetWindow, Window parentWindow)
        {
            //父级窗体原来的内容
            if (parentWindow.Content is not UIElement original)
            {
                return false;
            }
            // 清除父级窗口内容
            parentWindow.Content = null;

            //蒙板
            Grid layer = new() { Background = new SolidColorBrush(Color.FromArgb(128, 0, 0, 0)) };

            Grid container = new();

            //放入原来的内容
            container.Children.Add(original);
            //在上面放一层蒙板
            container.Children.Add(layer);

            //将装有原来内容和蒙板的容器赋给父级窗体
            parentWindow.Content = container;

            targetWindow.Owner = parentWindow;
            return targetWindow.ShowDialog();
        }
        #endregion

        #region 窗体关闭
        /// <summary>
        /// 窗体关闭
        /// </summary>
        /// <param name="window"></param>
        public static void HideWindowMask(this Window window)
        {
            // 容器Grid
            if (window.Content is not Grid grid)
            {
                return;
            }
            // 父级窗体原来的内容
            if (VisualTreeHelper.GetChild(grid, 0) is not UIElement original)
            {
                return;
            }

            // 将父级窗体原来的内容在容器Grid中移除
            grid.Children.Remove(original);
            // 赋给父级窗体
            window.Content = original;
        }
        #endregion
    }
}