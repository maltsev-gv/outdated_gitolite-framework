using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Resto.Framework.WpfCommon.Converters
{
    [ValueConversion(typeof(Thickness), typeof(Thickness))]
    public sealed class ThicknessNegateConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var source = (Thickness)value;

            return new Thickness(-source.Left, -source.Top, -source.Right, -source.Bottom);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Convert(value, targetType, parameter, culture);
        }
    }
}
