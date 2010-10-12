using System;
using System.Windows.Markup;

namespace Resto.Framework.WpfCommon.MarkupExtensions
{
    public sealed class DecimalExtension : MarkupExtension
    {
        public DecimalExtension(decimal value)
        {
            Value = value;
        }
        
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return Value;
        }

        private object Value { get; set; }
    }
}