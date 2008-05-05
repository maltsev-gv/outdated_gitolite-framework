using System.Drawing;

namespace Resto.Framework.Xml
{
    public class RMSColorConverter : AtomConverter
    {
        public override string Format(object value)
        {
            return ((Color) value).ToArgb().ToString();
        }

        public override object Parse(string text)
        {
            return Color.FromArgb(int.Parse(text));
        }
    }
}