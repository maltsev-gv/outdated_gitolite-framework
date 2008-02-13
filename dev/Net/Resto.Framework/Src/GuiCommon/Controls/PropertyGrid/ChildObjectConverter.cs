using System;
using System.ComponentModel;
using System.Globalization;

namespace Resto.Framework.UI.Common
{
    public sealed class ChildObjectConverter : ExpandableObjectConverter
    {
        public override bool CanConvertTo(ITypeDescriptorContext context, Type destType)
        {
            return destType == typeof(string);
        }

        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture,
          object value, Type destType)
        {
            if (value == null)
            {
                return "[значение не определено]";
            }
            else
            {
                return String.Empty;
            }
        }

    }
}