using System;
using System.Collections;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace Resto.Framework.WpfCommon.Converters
{
    public class ChainConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return ((IEnumerable)parameter)
                .Cast<ValueConverterInfo>()
                .Aggregate(value, (current, converterInfo) => converterInfo.Converter.Convert(current, typeof(object), converterInfo.Parameter, converterInfo.Culture ?? culture));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return ((IEnumerable)parameter)
                .Cast<ValueConverterInfo>()
                .Reverse()
                .Aggregate(value, (current, converterInfo) => converterInfo.Converter.ConvertBack(current, typeof(object), converterInfo.Parameter, converterInfo.Culture ?? culture));
        }
    }

}
