using System;
using System.Globalization;

namespace Resto.Framework.Xml
{
    public class IntConverter : AtomConverter
    {
        public override object Parse(string text)
        {
            return Int32.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);
        }
    }
}