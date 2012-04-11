using System;
using System.Globalization;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public sealed class ByteConverter : AtomConverter
    {
        protected override object Parse(string text)
        {
            return Byte.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);
        }
    }
}