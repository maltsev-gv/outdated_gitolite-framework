using System;
using System.Globalization;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public sealed class LongConverter : AtomConverter
    {
        protected override object Parse(string text)
        {
            return Int64.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);
        }
    }
}