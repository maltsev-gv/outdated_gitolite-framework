using System;

namespace Resto.Framework.Xml
{
    public class FloatConverter : AtomConverter
    {
        public override string Format(object value)
        {
            return Convert.ToString((float)value, DoubleConverter.NUMBER_INFO);
        }

        public override object Parse(string text)
        {
            return float.Parse(text, DoubleConverter.NUMBER_INFO);
        }
    }

}