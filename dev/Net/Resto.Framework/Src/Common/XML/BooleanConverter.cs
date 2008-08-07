using System;

namespace Resto.Framework.Xml
{
    public class BooleanConverter : AtomConverter
    {
        public override object Parse(string text)
        {
            return Boolean.Parse(text);
        }

        public override string ObjectToString(object value, int depth)
        {
            return (bool) value ? "true" : "false";
        }
    }
}