using System;
using System.Collections.Generic;

namespace Resto.Framework.Xml
{
    public class EnumConverter : AtomConverter
    {
        private readonly Dictionary<string, object> nameToValue = new Dictionary<string, object>();
        private readonly Dictionary<object, string> valueToName = new Dictionary<object, string>();

        public EnumConverter(Type enumType)
        {
            Array values = Enum.GetValues(enumType);
            for (int i = 0; i < values.Length; i++)
            {
                object value = values.GetValue(i);
                string name = Enum.GetName(enumType, value);
                nameToValue[name] = value;
                valueToName[value] = name;
            }
        }

        public override string Format(object value)
        {
            return valueToName[value];
        }

        public override object Parse(string text)
        {
            return nameToValue[text];
        }
    }

}