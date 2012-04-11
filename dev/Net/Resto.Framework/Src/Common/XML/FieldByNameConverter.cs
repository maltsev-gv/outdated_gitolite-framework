using System;
using System.Reflection;
using Resto.Framework.Data;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public sealed class FieldByNameConverter : AtomConverter
    {
        protected override object Parse(string val)
        {
            var lastDotPos = val.LastIndexOf('.');
            if (lastDotPos <= 0)
                throw new ArgumentException("Illegal field name: " + val);

            var typeName = val.Substring(0, lastDotPos);
            var fieldName = val.Substring(lastDotPos + 1);
            var type = EntitiesRegistryBase.GetType(typeName);
            return type.GetField(fieldName, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        }

        protected override string Format(object value)
        {
            if (value == null)
                return null;

            var fieldInfo = (FieldInfo)value;
            return EntitiesRegistryBase.GetClassName(fieldInfo.DeclaringType) + "." + fieldInfo.Name;
        }
    }
}