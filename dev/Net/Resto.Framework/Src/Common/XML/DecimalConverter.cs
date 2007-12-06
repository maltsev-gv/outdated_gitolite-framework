using System;

namespace Resto.Framework.Xml
{
    public class DecimalConverter : AtomConverter
    {
        public override string Format(object value)
        {
            return Convert.ToString((decimal)value, DoubleConverter.NUMBER_INFO);
        }
        public override object Parse(string text)
        {
            return new Decimal(Double.Parse(text, DoubleConverter.NUMBER_INFO));
        }
    }
}