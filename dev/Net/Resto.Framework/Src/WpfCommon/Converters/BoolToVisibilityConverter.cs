using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Resto.Framework.WpfCommon.Converters
{
    [ValueConversion(typeof(bool), typeof(Visibility))]
    public sealed class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (TrueIsVisible(parameter))
            {
                return (bool) value ? Visibility.Visible : Visibility.Collapsed;
            }
            return (bool)value ? Visibility.Collapsed : Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetTypes, object parameter, CultureInfo culture)
        {
            return TrueIsVisible(parameter) ? 
                (Visibility)value == Visibility.Visible : 
                (Visibility)value != Visibility.Visible;
        }

        private static bool TrueIsVisible(object parameter)
        {
            return (parameter == null || (parameter is bool && (bool)parameter));
        }
    }
}
