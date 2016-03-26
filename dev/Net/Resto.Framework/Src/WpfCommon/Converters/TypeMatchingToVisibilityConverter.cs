using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Resto.Framework.WpfCommon.Converters
{
    public sealed class TypeMatchingToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return Visibility.Collapsed;

            var typeToMatch = (Type)parameter;
            return typeToMatch.IsInstanceOfType(value)
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
