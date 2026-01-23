using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace Plant01.UI.Controls
{
    public partial class PagerControl : UserControl
    {
        public PagerControl()
        {
            InitializeComponent();
        }

        #region 自定义方法
        static PagerControl()
        {
            FirstPageEvent = EventManager.RegisterRoutedEvent("FirstPage", RoutingStrategy.Direct, typeof(RoutedEventHandler), typeof(PagerControl));
            PreviousPageEvent = EventManager.RegisterRoutedEvent("PreviousPage", RoutingStrategy.Direct, typeof(RoutedEventHandler), typeof(PagerControl));
            NextPageEvent = EventManager.RegisterRoutedEvent("NextPage", RoutingStrategy.Direct, typeof(RoutedEventHandler), typeof(PagerControl));
            LastPageEvent = EventManager.RegisterRoutedEvent("LastPage", RoutingStrategy.Direct, typeof(RoutedEventHandler), typeof(PagerControl));
            PageSizeChangeEvent = EventManager.RegisterRoutedEvent("PageSizeChange", RoutingStrategy.Direct, typeof(RoutedEventHandler), typeof(PagerControl));

            CurrentPageProperty = DependencyProperty.Register("CurrentPage", typeof(uint), typeof(PagerControl), new PropertyMetadata(1u, new PropertyChangedCallback(OnCurrentPageChanged)));
            TotalPageProperty = DependencyProperty.Register("TotalPage", typeof(uint), typeof(PagerControl), new PropertyMetadata(0u, new PropertyChangedCallback(OnTotalCountChanged)));
        }

        #region 控件参数
        /// <summary>
        /// 总共页数
        /// </summary>
        public uint TotalPages
        {
            get
            {
                return TotalCount / _PageSizes + (TotalCount % _PageSizes == 0 ? 0 : 1u);
            }
        }
        private uint _PageSizes = 30;
        /// <summary>
        /// 分页条数
        /// </summary>
        public uint PageSizes
        {
            get { return _PageSizes; }
        }

        private static readonly DependencyProperty CurrentPageProperty;
        /// <summary>
        /// 当前页
        /// </summary>
        public uint CurrentPage
        {
            get { return (uint)GetValue(CurrentPageProperty); }
            set { SetValue(CurrentPageProperty, value); }
        }
        private static void OnCurrentPageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is PagerControl p)
            {
                Run rCurrrent = (Run)p.FindName("rCurrentPage");
                rCurrrent.Text = e.NewValue.ToString();
            }
        }

        private static readonly DependencyProperty TotalPageProperty;
        /// <summary>
        /// 数据总数
        /// </summary>
        public uint TotalCount
        {
            get { return (uint)GetValue(TotalPageProperty); }
            set
            {
                SetValue(TotalPageProperty, value);
                ButtonEnabledSwitch();
            }
        }
        private static void OnTotalCountChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is PagerControl p)
            {
                Run rTotal = (Run)p.FindName("rTotalCount");
                rTotal.Text = e.NewValue.ToString();
            }
        }
        #endregion

        #region 自定义事件
        private static readonly RoutedEvent FirstPageEvent;
        private static readonly RoutedEvent PreviousPageEvent;
        private static readonly RoutedEvent NextPageEvent;
        private static readonly RoutedEvent LastPageEvent;
        private static readonly RoutedEvent PageSizeChangeEvent;

        public event RoutedEventHandler FirstPage
        {
            add { AddHandler(FirstPageEvent, value); }
            remove { RemoveHandler(FirstPageEvent, value); }
        }

        public event RoutedEventHandler PreviousPage
        {
            add { AddHandler(PreviousPageEvent, value); }
            remove { RemoveHandler(PreviousPageEvent, value); }
        }

        public event RoutedEventHandler NextPage
        {
            add { AddHandler(NextPageEvent, value); }
            remove { RemoveHandler(NextPageEvent, value); }
        }

        public event RoutedEventHandler LastPage
        {
            add { AddHandler(LastPageEvent, value); }
            remove { RemoveHandler(LastPageEvent, value); }
        }

        public event RoutedEventHandler PageSizeChange
        {
            add { AddHandler(PageSizeChangeEvent, value); }
            remove { RemoveHandler(PageSizeChangeEvent, value); }
        }

        private void FirstPageButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentPage = 1;
            ButtonEnabledSwitch();
            RaiseEvent(new RoutedEventArgs(FirstPageEvent, this));
        }

        private void PreviousPageButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentPage--;
            if (CurrentPage <= 1)
            {
                CurrentPage = 1;
            }
            ButtonEnabledSwitch();
            RaiseEvent(new RoutedEventArgs(PreviousPageEvent, this));
        }

        private void NextPageButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentPage++;
            if (CurrentPage > TotalPages)
            {
                CurrentPage = TotalPages;
            }
            ButtonEnabledSwitch();
            RaiseEvent(new RoutedEventArgs(NextPageEvent, this));
        }

        private void LastPageButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentPage = TotalPages;
            ButtonEnabledSwitch();
            RaiseEvent(new RoutedEventArgs(LastPageEvent, this));
        }

        private void PageSizeChanged_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CurrentPage = 1;
            var tag = ((ComboBoxItem)((ComboBox)sender).SelectedItem).Tag;
            _PageSizes = Convert.ToUInt32(tag);
            RaiseEvent(new RoutedEventArgs(PageSizeChangeEvent, this));
        }
        #endregion

        #endregion

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            ButtonEnabledSwitch();
        }

        private void ButtonEnabledSwitch()
        {
            FirstPageButton.IsEnabled = CurrentPage > 1;
            PreviousPageButton.IsEnabled = CurrentPage > 1;
            NextPageButton.IsEnabled = CurrentPage < TotalPages;
            LastPageButton.IsEnabled = CurrentPage < TotalPages;
        }
    }
}