using System;

namespace Resto.Framework.Xml
{
    public class TimeSpanConverter : AtomConverter
    {
        public override object Parse(string text)
        {
            return TimeSpan.Parse(text);
        }
    }
}
