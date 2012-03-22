using System;
using JetBrains.Annotations;

namespace Resto.Framework.Xml
{
    public sealed class EnumConverter : AtomConverter
    {
        private const string OldSeparator = "|";

        private readonly Type enumType;

        public EnumConverter([NotNull] Type enumType)
        {
            if (enumType == null) 
                throw new ArgumentNullException("enumType");

            if (!enumType.IsEnum)
                throw new ArgumentException("parameter enumType is not Enum Type", "enumType");

            this.enumType = enumType;
        }

        protected override string Format([NotNull] object value)
        {
            if (value == null)
                throw new ArgumentNullException("value");

            if (value.GetType() != enumType)
                throw new ArgumentException("value is not enum", "value");

            return Enum.Format(enumType, value, "f");
        }

        protected override object Parse([NotNull] string text)
        {
            if (text == null)
                throw new ArgumentNullException("text");

            //ƒл€ совместимости со старыми данными кеш-сервера, которые использовали | в качестве разделител€
            text = text.Replace(OldSeparator, ",");

            return Enum.Parse(enumType, text);
        }
    }
}