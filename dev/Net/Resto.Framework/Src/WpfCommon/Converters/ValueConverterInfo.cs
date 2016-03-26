using System.Windows.Data;

namespace Resto.Framework.WpfCommon.Converters
{
    public sealed class ValueConverterInfo
    {
        public IValueConverter Converter { get; set; }
        public object Parameter { get; set; }
    }
}
