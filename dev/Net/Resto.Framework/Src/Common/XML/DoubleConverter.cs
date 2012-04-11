using System;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public sealed class DoubleConverter : AtomConverter
    {
        protected override string Format(object value)
        {
            return Convert.ToString((double)value, NumberFormatInfo);
        }

        protected override object Parse(string text)
        {
            return double.Parse(text, NumberFormatInfo);
        }
    }
}