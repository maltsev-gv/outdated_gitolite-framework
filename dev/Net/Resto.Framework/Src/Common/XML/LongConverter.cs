using System;
using System.Globalization;

namespace Resto.Framework.Xml
{
    public class LongConverter : AtomConverter
    {
        public override object Parse(string text)
        {
            return Int64.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);
        }
    }

}