using System;
using System.Globalization;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public sealed class IntConverter : AtomConverter
    {
        protected override object Parse(string text)
        {
            return int.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);
        }
    }
}