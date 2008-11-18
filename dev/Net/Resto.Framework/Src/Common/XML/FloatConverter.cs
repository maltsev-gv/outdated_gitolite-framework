using System;

namespace Resto.Framework.Xml
{
    public class FloatConverter : AtomConverter
    {
        public static readonly System.Globalization.NumberFormatInfo NUMBER_INFO;

        static FloatConverter()
        {
            System.Globalization.CultureInfo ci =
               System.Globalization.CultureInfo.InstalledUICulture;
            NUMBER_INFO = (System.Globalization.NumberFormatInfo)
               ci.NumberFormat.Clone();
            NUMBER_INFO.NumberDecimalSeparator = ".";
        }

        public override string Format(object value)
        {
            return Convert.ToString((float)value, NUMBER_INFO);
        }

        public override object Parse(string text)
        {
            return float.Parse(text, NUMBER_INFO);
        }
    }

}