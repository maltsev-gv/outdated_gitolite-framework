using System;
using System.Collections.Generic;

namespace Resto.Framework.Xml
{
    /// <summary>
    ///  онвертер флагов в текст и обратно. 
    /// ћожно было сделать в разы проще (просто кастить к инту), но тогда в базе были бы числа, что 
    /// привело бы к невозможности банально переставл€ть элементы енума и вообще сдалало бы неудобным просмотр данных в базе
    /// </summary>
    public class FlagConverter : AtomConverter
    {
        private const string separator = "|";
        private static readonly string[] separatorSplitArg = new[] { separator };

        private readonly Dictionary<string, object> nameToValue = new Dictionary<string, object>();
        private readonly Dictionary<object, string> valueToName = new Dictionary<object, string>();

        public FlagConverter(Type enumType)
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
            var result = new List<string>();
            foreach (object item in nameToValue.Values)
            {
                if (((int) item & (int) value) != 0)
                    result.Add(valueToName[item]);
            }
            if (result.Count == 0)
                result.Add(valueToName[value]);
            return string.Join(separator, result.ToArray());
        }

        public override object Parse(string text)
        {
            object result = null;
            foreach (string str in text.Split(separatorSplitArg, StringSplitOptions.RemoveEmptyEntries))
            {
                if (result == null)
                    result = nameToValue[str];
                else
                    result = (int) result | (int) nameToValue[str];
            }
            return result;
        }
    }
}