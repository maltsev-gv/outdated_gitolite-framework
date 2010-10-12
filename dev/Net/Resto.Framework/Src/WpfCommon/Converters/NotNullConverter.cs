using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows;

namespace Resto.Framework.WpfCommon.Converters
{
    public class NotNullConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Equals(value, DependencyProperty.UnsetValue)
                ? DependencyProperty.UnsetValue
                : value is Guid
                ? (Guid)value != Guid.Empty
                : value != null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}

