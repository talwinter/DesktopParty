using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace DesktopOrganizer.Converters
{
    public class StringToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string colorCode && !string.IsNullOrEmpty(colorCode))
            {
                try
                {
                    return (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(colorCode);
                }
                catch
                {
                    // return Transparent if invalid
                }
            }
            return Colors.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
