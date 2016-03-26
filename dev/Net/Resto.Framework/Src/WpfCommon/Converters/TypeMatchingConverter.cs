using System;
using System.Globalization;
using System.Windows.Data;

namespace Resto.Framework.WpfCommon.Converters
{
    [ValueConversion(typeof(object), typeof(bool))]
    public sealed class TypeMatchingConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return false.ToBoxedBool();

            var typeToMatch = (Type)parameter;
            return typeToMatch.IsInstanceOfType(value).ToBoxedBool();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
