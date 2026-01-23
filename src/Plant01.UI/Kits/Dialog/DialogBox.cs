using System.Windows;

namespace Plant01.UI.Kits.Dialog
{
    public static class DialogBox
    {
        #region 弹出对话框
        /// <summary>
        /// 弹出对话框
        /// </summary>
        /// <param name="message"></param>
        /// <param name="title"></param>
        /// <param name="button"></param>
        /// <param name="image"></param>
        /// <param name="result"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        private static MessageBoxResult Show(string message, string title, MessageBoxButton button, MessageBoxImage image, MessageBoxResult result, MessageBoxOptions options)
        {
            return MessageBox.Show(message, title, button, image, result, options);
        }
        #endregion

        #region 确认框
        /// <summary>
        /// 确认框
        /// </summary>
        /// <param name="message">信息</param>
        /// <param name="title">标题</param>
        /// <returns>结果</returns>
        public static MessageBoxResult Confirm(string message, string title = "确认")
        {
            return Show(
                message,
                title,
                MessageBoxButton.YesNo,
                MessageBoxImage.Question,
                MessageBoxResult.No,
                MessageBoxOptions.None
            );
        }
        #endregion

        #region 信息框
        /// <summary>
        /// 信息框
        /// </summary>
        /// <param name="message">信息</param>
        /// <param name="title">标题</param>
        /// <returns>结果</returns>
        public static MessageBoxResult Info(string message, string title = "提示")
        {
            return Show(
                message,
                title,
                MessageBoxButton.OK,
                MessageBoxImage.Information,
                MessageBoxResult.OK,
                MessageBoxOptions.None
            );
        }
        #endregion

        #region 警告框
        /// <summary>
        /// 警告框
        /// </summary>
        /// <param name="message">信息</param>
        /// <param name="title">标题</param>
        /// <returns>结果</returns>
        public static MessageBoxResult Waring(string message, string title = "警告")
        {
            return Show(
                message,
                title,
                MessageBoxButton.OK,
                MessageBoxImage.Warning,
                MessageBoxResult.OK,
                MessageBoxOptions.None
            );
        }
        #endregion

        #region 成功框
        /// <summary>
        /// 成功框
        /// </summary>
        /// <param name="message">信息</param>
        /// <param name="title">标题</param>
        /// <returns>结果</returns>
        public static MessageBoxResult Success(string message, string title = "成功")
        {
            return Show(
                message,
                title,
                MessageBoxButton.OK,
                MessageBoxImage.Asterisk,
                MessageBoxResult.OK,
                MessageBoxOptions.None
            );
        }
        #endregion

        #region 错误框
        /// <summary>
        /// 错误框
        /// </summary>
        /// <param name="message">信息</param>
        /// <param name="title">标题</param>
        /// <returns>结果</returns>
        public static MessageBoxResult Error(string message, string title = "错误")
        {
            return Show(
                message,
                title,
                MessageBoxButton.OK,
                MessageBoxImage.Error,
                MessageBoxResult.OK,
                MessageBoxOptions.None
            );
        }
        #endregion
    }
}