using System;
using System.Globalization;

namespace Resto.Framework.Xml
{
    public class ByteConverter : AtomConverter
    {
        public override object Parse(string text)
        {
            return Byte.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);
        }
    }
}
