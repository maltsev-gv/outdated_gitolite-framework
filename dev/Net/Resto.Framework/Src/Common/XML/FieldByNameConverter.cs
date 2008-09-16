using System;
using System.Reflection;
using Resto.Framework.Data;

namespace Resto.Framework.Xml
{
    public class FieldByNameConverter : AtomConverter
    {
        public override object Parse(string val)
        {
            int lastDotPos = val.LastIndexOf('.');
            if (lastDotPos <= 0) throw new ArgumentException("Illegal field name: " + val);
            String typeName = val.Substring(0, lastDotPos);
            String fieldName = val.Substring(lastDotPos + 1);
            Type type = EntitiesRegistryBase.GetType(typeName);
            return type.GetField(fieldName, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        }

        public override string ObjectToString(object value, int depth)
        {
            return Format(value);
        }

        public override string Format(object value)
        {
            if (value == null)
                return null;
            var fieldInfo = (FieldInfo) value;
            return EntitiesRegistryBase.GetClassName(fieldInfo.DeclaringType) + "." + fieldInfo.Name;
        }
    }
}