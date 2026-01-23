using System.Globalization;
using System.Windows.Data;

namespace Plant01.UI.Converters
{
    public class EmptyValueConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
            {
                return "--";
            }
            var val = System.Convert.ToString(value);
            return string.IsNullOrWhiteSpace(val) ? "--" : val;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}