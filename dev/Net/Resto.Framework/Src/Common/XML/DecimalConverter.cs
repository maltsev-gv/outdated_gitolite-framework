using System;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public sealed class DecimalConverter : AtomConverter
    {
        protected override string Format(object value)
        {
            return Convert.ToString((decimal)value, NumberFormatInfo);
        }

        protected override object Parse(string text)
        {
            return new decimal(double.Parse(text, NumberFormatInfo));
        }
    }
}