using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows;

namespace Resto.Framework.WpfCommon.Converters
{
    public sealed class NotNullConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (Equals(value, DependencyProperty.UnsetValue))
                return DependencyProperty.UnsetValue;

            if (value is Guid)
                return ((Guid)value != Guid.Empty).ToBoxedBool();

            return (value != null).ToBoxedBool();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
