using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Plant01.UI.Controls
{
    public partial class NumberBoxControl : UserControl
    {
        public NumberBoxControl()
        {
            InitializeComponent();

            Loaded += NumberBox_Loaded;
        }

        #region 仅允许输入数字
        /// <summary>
        /// 仅允许输入数字
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void NumberBox_LimitNumber(object sender, TextCompositionEventArgs e)
        {
            var regex = new Regex("^[0-9]+");
            e.Handled = !regex.IsMatch(e.Text);
        }
        #endregion

        #region 窗体加载
        /// <summary>
        /// 窗体加载
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void NumberBox_Loaded(object sender, RoutedEventArgs e)
        {
            NumberBox.Text = Value.ToString();
        }
        #endregion

        #region 数据改变
        /// <summary>
        /// 数据改变
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void NumberBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            NumberBox.SelectionStart = NumberBox.Text.Length;
        }

        /// <summary>
        /// 失去焦点
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void NumberBox_LostFocus(object sender, RoutedEventArgs e)
        {
            _ = long.TryParse(NumberBox.Text, out long value);
            if (value > MaxValue)
            {
                value = MaxValue;
            }
            else if (value < MinValue)
            {
                value = MinValue;
            }
            Value = value;
        }
        #endregion

        #region MaxValue 属性
        private static readonly DependencyProperty MaxValueProperty = DependencyProperty.Register("MaxValue", typeof(long), typeof(DependencyObject), new PropertyMetadata(long.MaxValue));
        public long MaxValue
        {
            get
            {
                return (long)GetValue(MaxValueProperty);
            }
            set
            {
                SetValue(MaxValueProperty, value);
            }
        }
        #endregion

        #region MinValue 属性
        private static readonly DependencyProperty MinValueProperty = DependencyProperty.Register("MinValue", typeof(long), typeof(DependencyObject), new PropertyMetadata(long.MinValue));
        public long MinValue
        {
            get
            {
                return (long)GetValue(MinValueProperty);
            }
            set
            {
                SetValue(MinValueProperty, value);
            }
        }
        #endregion

        #region Value 属性
        private static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(long), typeof(DependencyObject), new PropertyMetadata(0L));
        public long Value
        {
            get
            {
                return (long)GetValue(ValueProperty);
            }
            set
            {
                SetValue(ValueProperty, value);
                NumberBox.Text = value.ToString();
            }
        }
        #endregion
    }
}