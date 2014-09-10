using System;
using System.Collections.Generic;
using System.Diagnostics;
using JetBrains.Annotations;

namespace Resto.Framework.Common.XmlSerialization.Serializers
{
    internal sealed class EnumSerializer<T> : BasePrimitiveValueTypeSerializer<T> where T : struct 
    {
        private const string OldSeparator = "|";
        private readonly Dictionary<T, string> valueToString;
        private readonly Dictionary<string, T> stringToValue;

        public EnumSerializer()
        {
            var enumType = typeof(T);

            if (!enumType.IsEnum)
                throw new InvalidOperationException(string.Format("Enum serializer support only enum generic types. Actual type is '{0}'.", enumType));

            var values = (T[])Enum.GetValues(enumType);
            valueToString = new Dictionary<T, string>(values.Length);
            stringToValue = new Dictionary<string, T>(values.Length);

            // ReSharper disable ForCanBeConvertedToForeach
            for (var i = 0; i < values.Length; i++)
            // ReSharper restore ForCanBeConvertedToForeach
            {
                var value = values[i];
                var str = Enum.Format(enumType, value, "f");
                valueToString.Add(value, str);
                stringToValue.Add(str, value);
            }
        }

        [NotNull]
        [Pure]
        protected override string ToStringCore(T value, bool _)
        {
            string result;
            return valueToString.TryGetValue(value, out result) 
                ? result 
                : Enum.Format(typeof(T), value, "f");
        }

        [Pure]
        protected override T DeserializeFromString([NotNull] string text)
        {
            Debug.Assert(text != null);

            //Для совместимости со старыми данными кеш-сервера, которые использовали «|» в качестве разделителя
            text = text.Replace(OldSeparator, ",");

            T result;
            return stringToValue.TryGetValue(text, out result) 
                ? result 
                : (T)Enum.Parse(typeof(T), text);
        }
    }
}