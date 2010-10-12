using System;
using System.Windows.Markup;

namespace Resto.Framework.WpfCommon.MarkupExtensions
{
    public sealed class BooleanExtension : MarkupExtension
    {
        private static readonly object True = true;
        private static readonly object False = false;
        private readonly object Value;

        public BooleanExtension(bool value)
        {
            Value = value ? True : False;
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return Value;
        }
    }
}
