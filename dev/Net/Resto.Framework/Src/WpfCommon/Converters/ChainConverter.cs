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
            var converterInfos = ((IEnumerable)parameter).Cast<ValueConverterInfo>().ToList();
            object result = value;
            foreach (var converterInfo in converterInfos)
            {
                result = converterInfo.Converter.Convert(result, typeof(object), converterInfo.Parameter, converterInfo.Culture ?? culture);
            }
            return result;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var converterInfos = ((IEnumerable)parameter).Cast<ValueConverterInfo>().ToList();
            object result = value;
            for (var i = converterInfos.Count - 1; i >= 0; i--)
            {
                var converterInfo = converterInfos[i];
                result = converterInfo.Converter.Convert(result, typeof(object), converterInfo.Parameter, converterInfo.Culture ?? culture);
            }
            return result;
        }
    }

}
