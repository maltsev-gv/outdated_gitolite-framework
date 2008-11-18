using System;
using System.Collections.Generic;

namespace Resto.Framework.Xml
{
    public class EnumConverter : AtomConverter
    {
        private readonly Dictionary<string, object> nameToValue = new Dictionary<string, object>();
        private readonly Dictionary<object, string> valueToName = new Dictionary<object, string>();
        private readonly Type enumType;

        public EnumConverter(Type enumType)
        {
            this.enumType = enumType;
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
            try
            {
                return valueToName[value];
            }
            catch (KeyNotFoundException)
            {
                return Enum.Format(enumType, value, "G");
            }
        }

        public override object Parse(string text)
        {
            try
            {
                return nameToValue[text];
            }
            catch (KeyNotFoundException)
            {
                return Enum.Parse(enumType, text);
            }
        }
    }

}