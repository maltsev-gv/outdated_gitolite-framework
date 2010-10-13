using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Data;

namespace Resto.Framework.WpfCommon.Converters
{
    public class EqualityConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length <= 1)
                throw new Exception("Not enough values. Must be 2 or more.");

            return values.Any(value => Equals(value, DependencyProperty.UnsetValue))
                ? DependencyProperty.UnsetValue
                : values.Skip(1).All(value => Equals(value, values[0]));
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
