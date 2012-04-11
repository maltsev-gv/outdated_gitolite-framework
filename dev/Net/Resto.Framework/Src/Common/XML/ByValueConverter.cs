using System;
using System.Reflection;
using System.Xml;
using Resto.Framework.Data;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public sealed class ByValueConverter : ITypeConverter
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
                throw new ConverterException("Type is not EntityContainer: " + entityContainerType);

            entityType = entityContainerType.GetGenericArguments()[0];
            cons = entityContainerType.GetConstructor(new [] { entityType });
            valueGetter = entityContainerType.GetProperty("Value").GetGetMethod();
        }

        public void WriteElementContent(XmlWriter writer, object value, bool byValue, IWriteContext context)
        {
            var entity = valueGetter.Invoke(value, new object[0]);
            XMLConverter.WriteObjectElementContent(entityType, entity, writer, true, context);
        }

        public object ReadElementContent(XmlReader reader, bool byValue, EntitiesCache context)
        {
            var entity = XMLConverter.ParseElement(entityType, reader, context, true);
            return cons.Invoke(new [] { entity });
        }

        public string ObjectToString(object value, int depth)
        {
            var entity = valueGetter.Invoke(value, new object[0]);
            return XMLConverter.ObjectToString(entity, depth);
        }
    }
}