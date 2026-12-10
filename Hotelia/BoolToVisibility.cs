using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Hotelia
{
    public class BoolToVisibility : IValueConverter
    {
        public static readonly BoolToVisibility Converter = new BoolToVisibility();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var activo = value is bool b && b;

            return activo ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is Visibility v && v == Visibility.Visible;
        }
    }
}
