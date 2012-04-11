using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Xml;
using Resto.Framework.Common;
using Resto.Framework.Data;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public sealed class CollectionConverter : ITypeConverter
    {
        private static readonly LogWrapper LogWrapper = new LogWrapper(typeof(CollectionConverter));

        private const string ItemTag = "i";

        private readonly Func<object> createInstance;
        private readonly Type elementType;
        private readonly Action<ICollection, object> methodAdd; 
        private readonly MethodInfo methodAddInfo;
        private readonly bool isByValueList;
        private readonly bool allowNulls;

        public CollectionConverter(Type colType, bool isByValueList, bool allowNulls)
        {
            if (!IsCollection(colType))
                throw new ArgumentException("Type is not collection: " + colType);

            var collectionType = Normalize(colType);

            elementType = GetElementType(collectionType);
            this.isByValueList = isByValueList;
            this.allowNulls = allowNulls;

            var cons = collectionType.GetConstructor(Type.EmptyTypes);
            if (cons == null)
                throw new ArgumentException(string.Format("Collection {0} with elements of type {1} has no default public constructor.",
                    collectionType, elementType), "colType");

            methodAddInfo = collectionType.GetMethod("Add", new[] { elementType });
            if (methodAddInfo == null)
                throw new ArgumentException(string.Format("Collection {0} with elements of type {1} has no public Add(item) method",
                    collectionType, elementType), "colType");


            var collectionParam = Expression.Parameter(typeof(ICollection), "collection");
            var itemParam = Expression.Parameter(typeof(object), "item");
            var collectionCast = Expression.ConvertChecked(collectionParam, collectionType);
            var itemCast = Expression.ConvertChecked(itemParam, elementType);
            var addCall = Expression.Call(collectionCast, methodAddInfo, itemCast);

            var lambda = Expression.Lambda(typeof(Action<ICollection, object>), addCall, collectionParam, itemParam);
            methodAdd = (Action<ICollection, object>)lambda.Compile();


            createInstance = ExpressionHelper.GetParameterlessCtorCall(cons);
        }

        private static Type GetElementType(Type collectionType)
        {
            var genericType = collectionType;
            while (!genericType.IsGenericType && genericType.BaseType != null)
            {
                genericType = genericType.BaseType;
            }

            var args = genericType.GetGenericArguments();
            if (args.Length == 0)
                throw new ArgumentException("Collection type is not generic");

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

        public void WriteElementContent(XmlWriter writer, object value, bool byValue, IWriteContext context)
        {
            foreach (var item in (ICollection)value)
            {
                XMLConverter.WriteObjectElement(ItemTag, elementType, item, writer, isByValueList, context);
            }
        }

        public object ReadElementContent(XmlReader reader, bool byValue, EntitiesCache context)
        {
            var coll = (ICollection)createInstance();

            if (reader.IsEmptyElement)
                return coll;

            var list = coll as IList;

            while (reader.Read())
            {
                switch (reader.NodeType)
                {
                    case XmlNodeType.Element:
                        if (!ItemTag.Equals(reader.Name))
                            throw new ConverterException("Collection item element must be named <" + ItemTag + ">, not " + reader.Name);

                        var item = XMLConverter.ParseElement(elementType, reader, context, isByValueList);
                        if (!allowNulls && item == null)
                        {
                            LogWrapper.Log.Warn("Null element in collection which does not supports nulls: " + elementType);
                        }
                        else
                        {
                            // если есть возможность - используем для добавления метод IList.Add
                            if (list != null)
                            {
                                list.Add(item);
                            }
                            else
                            {
                                try
                                {
                                    methodAdd(coll, item);
                                }
                                catch (NullReferenceException e)
                                {
                                    throw new ArgumentNullException(string.Format("Cannot add null value to collection of type '{0}'", coll.GetType()), e);
                                }
                                catch (InvalidCastException e)
                                {
                                    throw new ArgumentException(string.Format("Cannot add value of type '{0}' to collection of type '{1}'", item.GetType(), coll.GetType()), e);
                                }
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
            var coll = (ICollection)value;

            if (depth == 0)
                return "[..." + coll.Count + "]";

            var builder = new StringBuilder();

            foreach (var item in coll)
            {
                if (builder.Length > 0)
                    builder.Append(", ");
                builder.Append(XMLConverter.ObjectToString(item, depth - 1));
            }

            return "[" + builder + "]";
        }
    }
}