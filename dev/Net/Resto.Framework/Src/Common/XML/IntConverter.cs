using System.Globalization;

namespace Resto.Framework.Xml
{
    public sealed class IntConverter : AtomConverter
    {
        protected override object Parse(string text)
        {
            return int.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);
        }
    }
}