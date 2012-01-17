using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using JetBrains.Annotations;
using Resto.Framework.Common;
using Resto.Framework.Data;

namespace Resto.Framework.Xml
{
    public static class XMLConverter
    {
        #region Nested types
        [PublicAPI]
        public sealed class StringWriterWithEncoding : StringWriter
        {
            private readonly Encoding encoding;

            public StringWriterWithEncoding(Encoding encoding)
            {
                this.encoding = encoding;
            }

            public StringWriterWithEncoding(StringBuilder builder, Encoding encoding)
                : base(builder)
            {
                this.encoding = encoding;
            }

            public override Encoding Encoding
            {
                get { return encoding; }
            }
        }
        #endregion

        #region Consts
        private const string AttrType = "cls";
        #endregion

        private static readonly object convertersLock = new object();
        private static readonly Dictionary<Type, ITypeConverter> converters = new Dictionary<Type, ITypeConverter>();

        static XMLConverter()
        {
            lock (convertersLock)
            {
                converters[typeof(int)] = new IntConverter();
                converters[typeof(bool)] = new BooleanConverter();
                converters[typeof(bool?)] = new BooleanConverter();
                converters[typeof(Boolean)] = new BooleanConverter();
                converters[typeof(Int32)] = new IntConverter();
                converters[typeof(long)] = new LongConverter();
                converters[typeof(Int64)] = new LongConverter();
                converters[typeof(decimal)] = new DecimalConverter();
                converters[typeof(float)] = new FloatConverter();
                converters[typeof(double)] = new DoubleConverter();
                converters[typeof(string)] = new StringConverter();
                converters[typeof(Color)] = new RMSColorConverter();
                converters[typeof(DateTime)] = new DateConverter();
                converters[typeof(TimeSpan)] = new TimeSpanConverter();
                converters[typeof(Guid)] = new GuidConverter();
                converters[typeof(Type)] = new TypeByNameConverter();
                converters[typeof(FieldInfo)] = new FieldByNameConverter();
                converters[typeof(Byte)] = new ByteConverter();
            }
        }

        public static void AddConverter([NotNull] Type type, [NotNull] ITypeConverter typeConverter)
        {
            if (type == null)
                throw new ArgumentNullException("type");
            if (typeConverter == null)
                throw new ArgumentNullException("typeConverter");

            lock (convertersLock)
            {
                converters[type] = typeConverter;
            }
        }

        public static void RemoveConverter([NotNull] Type type)
        {
            if (type == null)
                throw new ArgumentNullException("type");

            lock (convertersLock)
            {
                converters.Remove(type);
            }
        }

        [NotNull]
        public static ITypeConverter GetConverter([NotNull] Type type)
        {
            if (type == null)
                throw new ArgumentNullException("type");

            lock (convertersLock)
            {
                ITypeConverter result;
                // сначала ищем в кеше конвертер для запрошенного типа
                if (converters.TryGetValue(type, out result))
                    return result;

                // если не находим - разворачиваем Nullable<T> в T (конвертер для них один и тот же)
                if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
                    type = type.GetGenericArguments()[0];

                // снова ищем в кеша
                if (converters.TryGetValue(type, out result))
                    return result;

                // если не нашли до сих пор - создаем новый конвертер и помещаем в кеш
                result = CreateConverter(type);
                converters[type] = result;
                return result;
            }
        }

        public static string GetXmlText(object value)
        {
            return GetXmlText(value, new WriteContext());
        }

        public static string GetXmlText(object value, WriteContext context)
        {
            var sb = new StringBuilder();
            StringWriter w = new StringWriterWithEncoding(sb, Encoding.UTF8);
            var settings = new XmlWriterSettings
                               {
                                   CheckCharacters = false,
                                   Encoding = Encoding.UTF8,
                                   OmitXmlDeclaration = context.OmitXmlDeclaration,
                                   Indent = context.FancyFormat,
                                   CloseOutput = true
                               };

            using (var writer = XmlWriter.Create(w, settings))
            {
                writer.WriteStartDocument();
                WriteObjectElement("r", value.GetType(), value, writer, true, context);
                writer.WriteEndDocument();
                writer.Flush();
            }
            return w.ToString();
        }

        public static void WriteXml<T>(Stream stream, T data, string tagName)
        {
            using (var writer = new XmlTextWriter(stream, Encoding.UTF8))
            {
                WriteObjectXml(data, writer, tagName);
            }
        }

        public static void WriteObjectElement(string name, Type type, object value, XmlWriter writer, bool byValue, WriteContext context)
        {
            writer.WriteStartElement(name);
            WriteObjectElementContent(type, value, writer, byValue, context);
            writer.WriteEndElement();
        }

        internal static void WriteObjectElementContent(Type type, object value, XmlWriter writer, bool byValue, WriteContext context)
        {
            if (value == null)
            {
                writer.WriteAttributeString("null", "1");
                writer.WriteString("");
            }
            else
            {
                if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
                    type = type.GetGenericArguments()[0];

                var actualType = value.GetType();
                if (value is Type)
                    actualType = typeof(Type);
                if (value is FieldInfo)
                    actualType = typeof(FieldInfo);
                if (actualType != type)
                    writer.WriteAttributeString(AttrType, EntitiesRegistryBase.GetClassName(actualType));

                GetConverter(actualType).WriteElementContent(writer, value, byValue, context);
            }
        }

        public static void WriteObjectXml<T>(T value, XmlWriter writer, string name)
        {
            writer.WriteStartDocument();
            WriteObjectElement(name, typeof(T), value, writer, true, new WriteContext());
            writer.WriteEndDocument();
        }

        public static T ParseXml<T>(string text, bool byValue)
        {
            return ParseXml<T>(new StringReader(text), byValue);
        }

        public static T ParseXml<T>(TextReader textReader, bool byValue)
        {
            return ParseXml<T>(new XmlTextReader(textReader), byValue);
        }

        public static T ParseXml<T>(Stream stream, bool byValue)
        {
            return ParseXml<T>(new XmlTextReader(stream), byValue);
        }

        public static T ParseXml<T>(XmlReader reader, bool byValue)
        {
            return ParseXml<T>(reader, new SimpleEntitiesCache(EntityManager.INSTANCE), byValue);
        }

        public static T ParseXml<T>(XmlReader reader, EntitiesCache context, bool byValue)
        {
            return (T)ParseXml(typeof(T), reader, context, byValue);
        }

        public static object ParseXml(Type type, XmlReader reader, EntitiesCache context, bool byValue)
        {
            while (reader.Read())
            {
                if (reader.NodeType == XmlNodeType.Element)
                    return ParseElement(type, reader, context, byValue);
            }

            throw new ConverterException("Root element not found");
        }

        public static object ParseElement(Type type, XmlReader reader, EntitiesCache context, bool byValue)
        {
            if ("1".Equals(reader.GetAttribute("null")))
            {
                if (!reader.IsEmptyElement)
                    while (reader.Read())
                    {
                        var nodeType = reader.NodeType;
                        if (nodeType == XmlNodeType.EndElement)
                        {
                            break;
                        }
                        if (nodeType == XmlNodeType.Element)
                        {
                            throw new ConverterException("Null values cannot have child elements");
                        }
                    }
                return null;
            }

            Type actualType;
            var typeName = reader.GetAttribute(AttrType);
            if (typeName != null && (!type.IsGenericType || !typeof(ByValue<>).IsAssignableFrom(type.GetGenericTypeDefinition())))
            {
                actualType = EntitiesRegistryBase.GetType(typeName);
                if (actualType.IsGenericTypeDefinition && type.IsInterface && type.IsGenericType)
                {
                    actualType = actualType.MakeGenericType(type.GetGenericArguments());
                }
                else if (!type.IsAssignableFrom(actualType))
                {
                    throw new ConverterException("Type " + actualType + " is not a subtype of " + type);
                }
            }
            else
            {
                actualType = type;
            }

            var converter = GetConverter(actualType);
            return converter.ReadElementContent(reader, byValue, context);
        }

        public static T DeepClone<T>(T obj)
        {
            var xml = GetXmlText(obj);
            return (T)ParseXml(obj.GetType(), new XmlTextReader(new StringReader(xml)), new UpdateEntitiesCache(EntityManager.INSTANCE), true);
        }

        public static void ShallowCopy<T>([NotNull] T from, [NotNull] T to)
        {
            if (ReferenceEquals(from, to))
                return;
            if (from.GetType() != to.GetType())
                throw new ConverterException("Cannot copy objects of different types: " + from.GetType() + " and " + to.GetType());

            var converter = (CompoundConverter)GetConverter(from.GetType());
            converter.ShallowCopy(from, to);
        }

        /// <summary>
        /// Копирует значение полей.
        /// </summary>
        /// <typeparam name="TFrom">Тип систочника.</typeparam>
        /// <typeparam name="TTo">Тип побъекта для установки полей. Должен совпадать или быть наследником <typeparamref name="TFrom"/>.</typeparam>
        /// <param name="from">Источник.</param>
        /// <param name="to">Объект для установки полей.</param>
        public static void FieldsCopy<TFrom, TTo>(TFrom from, TTo to)
            where TFrom : class
            where TTo : TFrom
        {
            var converter = (CompoundConverter)GetConverter(from.GetType());
            converter.FieldsCopy(from, to);
        }

        private static ITypeConverter CreateConverter(Type type)
        {
            if (type.Namespace == null)
                throw new RestoException(string.Format("Please, don't use classes without namespace. Type - {0}", type));
            if (type.IsPrimitive)
                throw new ArgumentException("Converters for primitive classes should be created manually");

            if (type.IsEnum)
                return new EnumConverter(type);

            if (IsEnumClass(type))
                return new EnumClassConverter(type);

            if (CollectionConverter.IsEntityContainer(type))
                return new CollectionConverter(type, true, true);

            if (CollectionConverter.IsCollection(type))
                return new CollectionConverter(type, false, CollectionConverter.IsNullsAllowed(type));

            if (DictionaryConverter.IsDictionary(type))
                return new DictionaryConverter(type);

            if (ByValueConverter.IsEntityContainer(type))
                return new ByValueConverter(type);

            if (typeof(Type).IsAssignableFrom(type))
                return new TypeByNameConverter();

            if (typeof(FieldInfo).IsAssignableFrom(type))
                return new FieldByNameConverter();

            if (!type.Namespace.StartsWith("System"))
                return new CompoundConverter(type);

            throw new ArgumentException("Cannot create converter for " + type);
        }

        private static Boolean IsEnumClass(ICustomAttributeProvider type)
        {
            return type.IsDefined(typeof(EnumClass), false);
        }

        private static Boolean IsFlag(ICustomAttributeProvider type)
        {
            return type.IsDefined(typeof(FlagsAttribute), false);
        }

        public static string ObjectToString(object value)
        {
            return ObjectToString(value, 5);
        }

        public static string ObjectToString(object value, int depth)
        {
            if (value == null)
                return "null";

            var converter = GetConverter(value.GetType());
            return converter.ObjectToString(value, depth);
        }

        public static bool ContentEquals(object o1, object o2)
        {
            if (o1 == o2)
                return true;
            if (o1 == null || o2 == null)
                return false;

            var xml1 = GetXmlText(o1);
            var xml2 = GetXmlText(o2);

            return xml1 == xml2;
        }
    }
}