using System;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public sealed class FloatConverter : AtomConverter
    {
        protected override string Format(object value)
        {
            return Convert.ToString((float)value, NumberFormatInfo);
        }

        protected override object Parse(string text)
        {
            return float.Parse(text, NumberFormatInfo);
        }
    }
}