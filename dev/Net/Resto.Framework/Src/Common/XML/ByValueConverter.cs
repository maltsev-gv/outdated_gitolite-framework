using System;
using System.Reflection;
using System.Xml;
using Resto.Framework.Data;

namespace Resto.Framework.Xml
{
    public class ByValueConverter : ITypeConverter
    {
        public static bool IsEntityContainer(Type type)
        {
            return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ByValue<>);
        }

        private readonly Type entityType;
        private readonly ConstructorInfo cons;
        private readonly MethodInfo valueGetter;

        public ByValueConverter(Type entityContainerType)
        {
            if (!IsEntityContainer(entityContainerType))
            {
                throw new ConverterException("Type is not EntityContainer: " + entityContainerType);
            }

            entityType = entityContainerType.GetGenericArguments()[0];
            cons = entityContainerType.GetConstructor(new Type[] { entityType });
            valueGetter = entityContainerType.GetProperty("Value").GetGetMethod();
        }

        public void WriteElementContent(XmlTextWriter writer, object value, bool byValue, WriteContext context)
        {
            object entity = valueGetter.Invoke(value, new object[0]);
            XMLConverter.WriteObjectElementContent(entityType, entity, writer, true, context);
        }

        public object ReadElementContent(XmlTextReader reader, bool byValue, EntitiesCache context)
        {
            object entity = XMLConverter.ParseElement(entityType, reader, context, true);
            return cons.Invoke(new object[] { entity });
        }

        public string ObjectToString(object value, int depth)
        {
            object entity = valueGetter.Invoke(value, new object[0]);
            return XMLConverter.ObjectToString(entity, depth);
        }
    }

}