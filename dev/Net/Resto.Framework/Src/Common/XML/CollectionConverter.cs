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

        private readonly Type collectionType;
        protected readonly Type elementType;
        private readonly MethodInfo methodAdd;
        private readonly bool isByValueList;
        private readonly bool allowNulls;

        public CollectionConverter(Type colType, bool isByValueList, bool allowNulls)
        {
            if (!IsCollection(colType))
            {
                throw new ArgumentException("Type is not collection: " + colType);
            }

            collectionType = Normalize(colType);

            elementType = GetElementType(collectionType);
            this.isByValueList = isByValueList;
            this.allowNulls = allowNulls;

            ConstructorInfo cons = collectionType.GetConstructor(Type.EmptyTypes);
            if (cons == null)
                throw new ArgumentException(string.Format("Collection {0} with elements of type {1} has no default public constructor.",
                    collectionType, elementType), "colType");

            methodAdd = collectionType.GetMethod("Add", new[] { elementType });
            if (methodAdd == null)
                throw new ArgumentException(string.Format("Collection {0} with elements of type {1} has no public Add(item) method",
                    collectionType, elementType), "colType");
        }

        private static Type GetElementType(Type collectionType)
        {
            Type genericType = collectionType;
            while (!genericType.IsGenericType && genericType.BaseType != null)
            {
                genericType = genericType.BaseType;
            }
            Type[] args = genericType.GetGenericArguments();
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

        public void WriteElementContent(XmlWriter writer, object value, bool byValue, WriteContext context)
        {
            foreach (var item in (ICollection)value)
            {
                XMLConverter.WriteObjectElement(itemTag, elementType, item, writer, isByValueList, context);
            }
        }

        public object ReadElementContent(XmlReader reader, bool byValue, EntitiesCache context)
        {
            object value = Activator.CreateInstance(collectionType, true);

            IList list = value as IList;
            ICollection coll = list == null ? (ICollection)value : null;

            if (reader.IsEmptyElement) return list ?? coll;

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
                            // если есть возможность - используем для добавления метод IList.Add, он быстрее, чем вызов через Reflection
                            if (list != null)
                            {
                                list.Add(item);
                            }
                            else
                            {
                                methodAdd.Invoke(coll, new[] { item });
                            }
                        }
                        break;

                    case XmlNodeType.EndElement:
                        return list ?? coll;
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
            StringBuilder builder = new StringBuilder();

            foreach (var item in coll)
            {
                if (builder.Length > 0) builder.Append(", ");
                builder.Append(XMLConverter.ObjectToString(item, depth - 1));
            }

            return "[" + builder + "]";
        }
    }

}