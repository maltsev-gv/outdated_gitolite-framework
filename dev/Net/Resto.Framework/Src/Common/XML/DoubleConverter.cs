using System;

namespace Resto.Framework.Xml
{
    public class DoubleConverter : AtomConverter
    {
        public static readonly System.Globalization.NumberFormatInfo NUMBER_INFO;

        static DoubleConverter()
        {
            System.Globalization.CultureInfo ci =
               System.Globalization.CultureInfo.InstalledUICulture;
            NUMBER_INFO = (System.Globalization.NumberFormatInfo)
               ci.NumberFormat.Clone();
            NUMBER_INFO.NumberDecimalSeparator = ".";
        }

        public override string Format(object value)
        {
            return Convert.ToString((double)value, NUMBER_INFO);
        }

        public override object Parse(string text)
        {
            return Double.Parse(text, NUMBER_INFO);
        }
    }

}