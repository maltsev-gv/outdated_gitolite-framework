using System;
using System.Reflection;

namespace Resto.Framework.Xml
{
    public class EnumClassConverter : AtomConverter
    {
        private readonly MethodInfo methodParse;
        private readonly PropertyInfo propertyValue;

        public EnumClassConverter(Type enumClassType)
        {
            methodParse = enumClassType.GetMethod("Parse", new Type[] { typeof(string) });
            propertyValue = enumClassType.GetProperty("_Value", typeof(string));
            if (!methodParse.IsStatic)
            {
                throw new ConverterException("Cannot find static method Parse(string) in " + enumClassType);
            }
        }

        public override string Format(object value)
        {
            return (string)propertyValue.GetValue(value, new object[] { });
        }

        public override object Parse(string text)
        {
            return methodParse.Invoke(null, new object[] { text });
        }
    }

}