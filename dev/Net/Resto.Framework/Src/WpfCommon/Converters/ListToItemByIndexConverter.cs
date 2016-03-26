using System;
using System.Collections;
using System.Linq;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Resto.Framework.WpfCommon.Converters
{
    public sealed class ListToItemByIndexConverter : IValueConverter, IMultiValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (Equals(value, DependencyProperty.UnsetValue))
                return DependencyProperty.UnsetValue;

            var index = (int)parameter;
            var list = (IList)value;
            return list.Count <= index ? DependencyProperty.UnsetValue : list[index];
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Contains(DependencyProperty.UnsetValue))
                return DependencyProperty.UnsetValue;

            var list = (IList)values[0];
            var count = (int)values[1];
            // индекс передаётся либо через параметр (если константа), либо через биндинг (если вычисляемое значение).
            var index = (int)(values.Length > 2 ? values[2] : parameter);
            return count <= index ? DependencyProperty.UnsetValue : list[index];
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
