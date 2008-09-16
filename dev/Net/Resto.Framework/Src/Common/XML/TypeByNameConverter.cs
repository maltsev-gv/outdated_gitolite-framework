using System;
using Resto.Framework.Data;

namespace Resto.Framework.Xml
{
    public class TypeByNameConverter : AtomConverter
    {
        public override object Parse(string text)
        {
            return EntitiesRegistryBase.GetType(text);
        }

        public override string ObjectToString(object value, int depth)
        {
            return Format(value);
        }

        public override string Format(object value)
        {
            if (value == null)
                return null;
            return EntitiesRegistryBase.GetClassName((Type) value);
        }
    }
}