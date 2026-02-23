using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace CleanSlate.UI.Converters
{
    /// <summary>
    /// Converts boolean values to colors for status indicators
    /// </summary>
    public class BooleanToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                return boolValue ? 
                    new SolidColorBrush(Colors.LimeGreen) : 
                    new SolidColorBrush(Colors.Red);
            }
            
            return new SolidColorBrush(Colors.Gray);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}