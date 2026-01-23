using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Plant01.UI.Converters
{
    public class NoDataConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!int.TryParse(value?.ToString(), out int val))
            {
                return Visibility.Visible;
            }
            if (val == 0)
            {
                return Visibility.Visible;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}