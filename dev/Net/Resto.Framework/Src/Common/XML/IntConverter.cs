using System;

namespace Resto.Framework.Xml
{
    public class IntConverter : AtomConverter
    {
        public override object Parse(string text)
        {
            return Int32.Parse(text);
        }
    }
}