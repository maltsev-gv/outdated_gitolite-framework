using System;

namespace Resto.Framework.Xml
{
    public class StringConverter : AtomConverter
    {
        public override object Parse(string text)
        {
            return text.Replace(Environment.NewLine, "\n").Replace("\n", Environment.NewLine);
        }
    }
}