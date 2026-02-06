using Plant01.WCS.Cores.Helpers;

using System.Globalization;
using System.Windows.Data;

namespace Plant01.WCS.Cores.Converters
{
    public class ToSegmentConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            bool isPutCompleted = (bool)values[0];
            if (!isPutCompleted)
            {
                return "--";
            }

            string udid = values[1].ToString();
            short putDestination = (short)values[2];
            short putSegment = (short)values[3];
            short transferSegmentStart = (short)values[4];
            bool[] grabbedArray = (bool[])values[5];

            var dbContext = Instances.GetDbContextAsync().Result;

            var device = dbContext.PackingDevice.Single(m => m.LineCode == udid);

            if (putDestination == 1) // 托盘位
            {
                var (floor, slots) = PackingHelper.GetSegmentElements(device.Lay, device.MaterialBoxRow, device.MaterialBoxColumn, putSegment, grabbedArray);
                return $"[ 托盘 {floor} 层 ] {string.Join(", ", slots)}";
            }
            else if (putDestination == 2) // 中转台
            {
                var pos = grabbedArray.Where(m => m).Select((v, idx) => transferSegmentStart + idx);
                if (!device.Clockwise)
                {
                    pos = pos.OrderByDescending(m => m);
                }
                return $"[ 中转台 ] {string.Join(", ", pos)}";
            }
            else
            {
                return "--";
            }
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
