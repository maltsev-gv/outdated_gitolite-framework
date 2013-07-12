using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public class EnumConverter : AtomConverter
    {
        private const string OldSeparator = "|";

        protected readonly Type enumType;
        private readonly Dictionary<object, string> valueToString;
        private readonly Dictionary<string, object> stringToValue;

        public EnumConverter([NotNull] Type enumType)
        {
            if (enumType == null) 
                throw new ArgumentNullException("enumType");

            if (!enumType.IsEnum)
                throw new ArgumentException("parameter enumType is not Enum Type", "enumType");

            this.enumType = enumType;

            valueToString = Enum.GetValues(enumType).Cast<object>().ToDictionary(value => value, value => Enum.Format(enumType, value, "f"));
            stringToValue = valueToString.ToDictionary(kvp => kvp.Value, kvp => kvp.Key);
        }

        protected override string Format([NotNull] object value)
        {
            if (value == null)
                throw new ArgumentNullException("value");

            if (value.GetType() != enumType)
                throw new ArgumentException("value is not enum", "value");

            string result;
            return valueToString.TryGetValue(value, out result) ? result : Enum.Format(enumType, value, "f");
        }

        protected override object Parse([NotNull] string text)
        {
            if (text == null)
                throw new ArgumentNullException("text");

            //Для совместимости со старыми данными кеш-сервера, которые использовали «|» в качестве разделителя
            text = text.Replace(OldSeparator, ",");

            object result;
            return stringToValue.TryGetValue(text, out result) ? result : Enum.Parse(enumType, text);
        }
    }
}