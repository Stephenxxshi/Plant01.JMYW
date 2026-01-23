using System.Globalization;
using System.Windows.Data;

namespace Plant01.UI.Converters
{
    public class DateTimeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var val = value?.ToString();
            if (DateTime.TryParse(val, out DateTime date))
            {
                return date.ToString("yyyy-MM-dd HH:mm:ss");
            }
            return "--";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}