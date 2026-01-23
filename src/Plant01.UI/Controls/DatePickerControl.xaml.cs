using System.Windows;
using System.Windows.Controls;

namespace Plant01.UI.Controls
{
    public partial class DatePickerControl : UserControl
    {
        public DatePickerControl()
        {
            InitializeComponent();
        }

        #region 私有方法
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            DatePickerBox.DisplayDateEnd = DateTime.Today;
        }

        private void DatePickerBox_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            DatePickerBox.IsDropDownOpen = true;
        }
        #endregion

        #region 公开方法
        /// <summary>
        /// 获取选择的日期
        /// </summary>
        public string Value
        {
            get
            {
                return DatePickerBox.Text;
            }
            set
            {
                DatePickerBox.Text = value ?? DateTime.Now
                    .AddDays(1 - DateTime.Now.Day)
                    .Date
                    .AddMonths(1)
                    .AddSeconds(-1)
                    .ToString("yyyy-MM-dd");
            }
        }
        #endregion
    }
}