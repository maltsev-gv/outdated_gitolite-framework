using System;
using System.Globalization;
using System.Windows.Data;

namespace Resto.Framework.WpfCommon.Converters
{
    public sealed class MultiLambdaConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            return LambdaConverter.Invoke(parameter.ToString(), values);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
