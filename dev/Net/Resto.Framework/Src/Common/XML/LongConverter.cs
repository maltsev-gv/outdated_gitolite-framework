using System;

namespace Resto.Framework.Xml
{
    public class LongConverter : AtomConverter
    {
        public override object Parse(string text)
        {
            return Int64.Parse(text);
        }
    }

}