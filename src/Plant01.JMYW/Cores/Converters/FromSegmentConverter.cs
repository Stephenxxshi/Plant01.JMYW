using System.Globalization;
using System.Windows.Data;

using Plant01.WCS.Cores.Helpers;

namespace Plant01.WCS.Cores.Converters
{
    public class FromSegmentConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            bool isPutCompleted = (bool)values[0];
            if (!isPutCompleted)
            {
                return "--";
            }

            short grabbedSegment = (short)values[1];
            bool[] grabbedArray = (bool[])values[2];

            try
            {
                PackingHelper.ParseGrabbedSegment(grabbedSegment, grabbedArray, out short linePos, out short[] slots);

                var _pos = linePos switch
                {
                    20 => "20线",
                    24 => "24线",
                    3 => "中转台",
                    _ => "--"
                };
                return $"[ {_pos} ] {string.Join(", ", slots)}";
            }
            catch
            {
                return "Err";
            }
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
