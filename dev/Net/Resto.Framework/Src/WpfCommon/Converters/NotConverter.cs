using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Resto.Framework.WpfCommon.Converters
{
    [ValueConversion(typeof(bool), typeof(bool))]
    public class NotConverter : IValueConverter
    {
        #region Implementation of IValueConverter

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Equals(value, DependencyProperty.UnsetValue) ? DependencyProperty.UnsetValue : !(bool)value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Equals(value, DependencyProperty.UnsetValue) ? DependencyProperty.UnsetValue : !(bool)value;
        }

        #endregion
    }
}
