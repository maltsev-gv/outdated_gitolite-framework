using System;
using System.Windows.Markup;

namespace Resto.Framework.WpfCommon.MarkupExtensions
{
    public class DateTimeExtension : MarkupExtension
    {
        public DateTimeExtension(DateTime value)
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