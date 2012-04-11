using System;
using System.Drawing;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public sealed class RMSColorConverter : AtomConverter
    {
        protected override string Format(object value)
        {
            return ((Color)value).ToArgb().ToString();
        }

        protected override object Parse(string text)
        {
            return Color.FromArgb(int.Parse(text));
        }
    }
}