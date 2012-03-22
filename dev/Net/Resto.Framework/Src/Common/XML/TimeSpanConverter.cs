using System;

namespace Resto.Framework.Xml
{
    public sealed class TimeSpanConverter : AtomConverter
    {
        protected override object Parse(string text)
        {
            return TimeSpan.Parse(text);
        }
    }
}