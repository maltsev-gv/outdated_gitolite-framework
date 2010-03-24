using System;
using JetBrains.Annotations;

namespace Resto.Framework.Xml
{
    public class EnumConverter : AtomConverter
    {
        private const string oldSeparator = "|";
        
        private readonly Type enumType;

        public EnumConverter([NotNull] Type enumType)
        {
            if (enumType == null) 
                throw new ArgumentNullException("enumType");

            if (!typeof(Enum).IsAssignableFrom(enumType))
                throw new ArgumentNullException("parameter enumType is not Enum Type");

            this.enumType = enumType;
        }

        public override string Format([NotNull] object value)
        {
            if (value == null)
                throw new ArgumentNullException("value");

            if (!value.GetType().Equals(enumType))
                throw new ArgumentException("value is not enum", "value");

            return Enum.Format(enumType, value, "f");
        }

        public override object Parse([NotNull] string text)
        {
            if (text == null)
                throw new ArgumentNullException("text");

            //ƒл€ совместимости со старыми данными кеш-сервера, которые использовали | в качестве разделител€
            text = text.Replace(oldSeparator, ",");

            return Enum.Parse(enumType, text);
        }
    }

}