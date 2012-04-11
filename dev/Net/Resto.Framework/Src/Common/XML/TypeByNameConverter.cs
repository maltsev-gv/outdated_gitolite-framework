using System;
using Resto.Framework.Data;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public sealed class TypeByNameConverter : AtomConverter
    {
        protected override object Parse(string text)
        {
            return EntitiesRegistryBase.GetType(text);
        }

        protected override string Format(object value)
        {
            return value == null ? null : EntitiesRegistryBase.GetClassName((Type) value);
        }
    }
}