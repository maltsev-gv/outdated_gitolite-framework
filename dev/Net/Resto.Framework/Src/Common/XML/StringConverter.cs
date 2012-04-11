using System;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public sealed class StringConverter : AtomConverter
    {
        protected override object Parse(string text)
        {
            return text.Replace(Environment.NewLine, "\n").Replace("\n", Environment.NewLine);
        }
    }
}