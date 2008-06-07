using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Xml;
using Resto.Framework.Common;
using Resto.Framework.Data;

namespace Resto.Framework.Xml
{
    public class CollectionConverter : ITypeConverter
    {
        private static readonly LogWrapper logWrapper = new LogWrapper(typeof(CollectionConverter));

        private const string itemTag = "i";

        private readonly ConstructorInfo cons;
        protected readonly Type elementType;
        private readonly MethodInfo methodAdd;
        private readonly bool isByValueList;
        private readonly bool allowNulls;

        public CollectionConverter(Type collectionType, bool isByValueList, bool allowNulls)
        {
            if (!IsCollection(collectionType))
            {
                throw new ArgumentException("Type is not collection: " + collectionType);
            }

            collectionType = Normalize(collectionType);

            elementType = GetElementType(collectionType);
            this.isByValueList = isByValueList;
            this.allowNulls = allowNulls;

            cons = collectionType.GetConstructor(new Type[0]);
            if (cons == null) throw new ArgumentException();

            methodAdd = collectionType.GetMethod("Add", new Type[] { elementType });
            if (methodAdd == null) throw new ArgumentException();
        }

        private static Type GetElementType(Type collectionType)
        {
            Type[] args = collectionType.GetGenericArguments();
            if (args.Length == 0) throw new ArgumentException("Collection type is not generic");
            return args[0];
        }

        private static Type Normalize(Type type)
        {
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ICollection<>))
                return typeof(List<>).MakeGenericType(type.GetGenericArguments());
            return type;
        }

        public static bool IsCollection(Type type)
        {
            type = Normalize(type);
            return typeof(ICollection).IsAssignableFrom(type) && !DictionaryConverter.IsDictionary(type);
        }

        public static bool IsNullsAllowed(Type type)
        {
            return !(type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Set<>));
        }

        public static bool IsEntityContainer(Type type)
        {
            return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ByValueList<>);
        }

        public void WriteElementContent(XmlTextWriter writer, object value, bool byValue, WriteContext context)
        {
            ICollection coll = (ICollection)value;
            IEnumerator en = coll.GetEnumerator();

            while (en.MoveNext())
            {
                object item = en.Current;
                XMLConverter.WriteObjectElement(itemTag, elementType, item, writer, isByValueList, context);
            }
        }

        public object ReadElementContent(XmlTextReader reader, bool byValue, EntitiesCache context)
        {
            object value = cons.Invoke(new object[0]);
            ICollection coll = (ICollection)value;

            if (reader.IsEmptyElement) return coll;

            while (reader.Read())
            {
                switch (reader.NodeType)
                {
                    case XmlNodeType.Element:
                        if (!itemTag.Equals(reader.Name))
                        {
                            throw new ConverterException("Collection item element must be named <" + itemTag + ">, not " + reader.Name);
                        }
                        object item = XMLConverter.ParseElement(elementType, reader, context, isByValueList);
                        if (!allowNulls && item == null)
                        {
                            logWrapper.Log.Warn("Null element in collection which does not supports nulls: " + elementType);
                        }
                        else
                        {
                            methodAdd.Invoke(coll, new object[] { item });
                        }
                        break;

                    case XmlNodeType.EndElement:
                        return coll;
                }
            }

            throw new ConverterException("Unexpected end of data");
        }

        public string ObjectToString(object value, int depth)
        {
            ICollection coll = (ICollection)value;

            if (depth == 0)
            {
                return "[..." + coll.Count + "]";
            }
            else
            {
                StringBuilder builder = new StringBuilder();

                IEnumerator en = coll.GetEnumerator();

                while (en.MoveNext())
                {
                    object item = en.Current;
                    if (builder.Length > 0) builder.Append(", ");
                    builder.Append(XMLConverter.ObjectToString(item, depth - 1));
                }

                return "[" + builder + "]";
            }
        }
    }

}