using System;
using Resto.Framework.Common;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public sealed class GuidConverter : AtomConverter
    {
        protected override object Parse(string text)
        {
            return GuidGenerator.ParseGuid(text);
        }

        protected override string Format(object value)
        {
            var id = (Guid)value;
            return GuidGenerator.FormatGuid(id);
        }
    }
}