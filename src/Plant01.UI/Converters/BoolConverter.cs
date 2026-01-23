using System.Globalization;
using System.Windows.Data;

namespace Plant01.UI.Converters
{
    public class BoolConverter : IValueConverter
    {
        public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!int.TryParse(value?.ToString(), out int val))
            {
                return false;
            }
            return val switch
            {
                1 => true,
                _ => false
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}