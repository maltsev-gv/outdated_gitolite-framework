using System;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public sealed class TimeSpanConverter : AtomConverter
    {
        protected override object Parse(string text)
        {
            return TimeSpan.Parse(text);
        }
    }
}