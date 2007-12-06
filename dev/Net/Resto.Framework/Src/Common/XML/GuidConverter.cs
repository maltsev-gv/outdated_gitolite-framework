using System;
using Resto.Framework.Common;

namespace Resto.Framework.Xml
{
    public class GuidConverter : AtomConverter
    {
        public override object Parse(string text)
        {
            return GuidGenerator.ParseGuid(text);
        }

        public override string Format(object value)
        {
            Guid id = (Guid)value;
            return GuidGenerator.FormatGuid(id);
        }


        public override string ObjectToString(object value, int depth)
        {
            return Format(value);
        }
    }
}