using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Resto.Framework.WpfCommon.Converters
{
    [ValueConversion(typeof(Enum), typeof(bool))]
    public class NotEqualToParameterToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value == null ? DependencyProperty.UnsetValue : !value.Equals(parameter);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return null;
            return (bool)value ? Binding.DoNothing : parameter;
        }
    }
}
