using System;

namespace Resto.Framework.Xml
{
    public class BooleanConverter : AtomConverter
    {
        public override object Parse(string text)
        {
            return Boolean.Parse(text);
        }
    }
}