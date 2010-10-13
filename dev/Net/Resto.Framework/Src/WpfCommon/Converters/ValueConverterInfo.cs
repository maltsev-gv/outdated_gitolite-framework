using System.Globalization;
using System.Windows.Data;

namespace Resto.Framework.WpfCommon.Converters
{
    public class ValueConverterInfo
    {
        public IValueConverter Converter { get; set; }
        public object Parameter { get; set; }
        public CultureInfo Culture { get; set; }
    }
}
