using System;
using System.Collections;
using System.Text;
using System.Xml;
using Resto.Framework.Common;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public sealed class DictionaryConverter : ITypeConverter
    {
        private static readonly LogWrapper LogWrapper = new LogWrapper(typeof(DictionaryConverter));

        private const string KeyTag = "k";
        private const string ValTag = "v";

        private readonly Func<object> createInstance;
        private readonly Type keysType;
        private readonly Type valuesType;

        public DictionaryConverter(Type dictionaryType)
        {
            if (!IsDictionary(dictionaryType))
                throw new ArgumentException("Type is not a dictionary");

            var genericType = dictionaryType;
            while (!genericType.IsGenericType && genericType.BaseType != null)
            {
                genericType = genericType.BaseType;
            }

            if (!genericType.IsGenericType)
                throw new ArgumentException("Dictionary must be generic");

            var args = genericType.GetGenericArguments();
            if (args.Length < 2)
                throw new ArgumentException("Not enough type arguments");

            keysType = args[0];
            valuesType = args[1];

            var ctorInfo = dictionaryType.GetConstructor(Type.EmptyTypes);
            if (ctorInfo == null)
                throw new ArgumentException();

            createInstance = ExpressionHelper.GetParameterlessCtorCall(ctorInfo);
        }

        public static bool IsDictionary(Type type)
        {
            return typeof(IDictionary).IsAssignableFrom(type);
        }

        public void WriteElementContent(XmlWriter writer, object value, bool byValue, IWriteContext context)
        {
            foreach (DictionaryEntry item in (IDictionary)value)
            {
                XMLConverter.WriteObjectElement(KeyTag, keysType, item.Key, writer, false, context);
                XMLConverter.WriteObjectElement(ValTag, valuesType, item.Value, writer, false, context);
            }
        }

        public object ReadElementContent(XmlReader reader, bool byValue, EntitiesCache context)
        {
            var dict = (IDictionary)createInstance();

            if (reader.IsEmptyElement)
                return dict;

            while (reader.Read())
            {
                switch (reader.NodeType)
                {
                    case XmlNodeType.Element:
                        if (reader.Name != KeyTag)
                            throw new ConverterException("Dictionary key element should be named <" + KeyTag + ">, not " + reader.Name);

                        var keyItem = XMLConverter.ParseElement(keysType, reader, context, false);
                        var valueItem = ReadValue(reader, context);
                        if (keyItem != null)
                        {
                            if (dict.Contains(keyItem))
                            {
                                LogWrapper.Log.WarnFormat(
                                    "Key already exists. Can not add item with key '{0}' and value '{1}'",
                                    XMLConverter.ObjectToString(keyItem),
                                    XMLConverter.ObjectToString(valueItem));
                            }
                            else
                            {
                                dict.Add(keyItem, valueItem);
                            }
                        }
                        else
                            LogWrapper.Log.Warn("Null key in dictionary: " + keysType);
                        break;

                    case XmlNodeType.EndElement:
                        return dict;
                }
            }

            throw new ConverterException("Unexpected end of data");
        }

        private object ReadValue(XmlReader reader, EntitiesCache context)
        {
            while (reader.Read())
            {
                switch (reader.NodeType)
                {
                    case XmlNodeType.Element:
                        if (reader.Name != ValTag)
                            throw new ConverterException("Dictionary value element should be named <" + ValTag + ">, not " + reader.Name);

                        return XMLConverter.ParseElement(valuesType, reader, context, false);

                    case XmlNodeType.EndElement:
                        throw new ConverterException("Cannot read dictionary value: unexpected close tag");
                }
            }

            throw new ConverterException("Unexpected end of data");
        }

        public string ObjectToString(object value, int depth)
        {
            var dict = (IDictionary)value;

            if (depth == 0)
                return "{..." + dict.Count + "}";

            var builder = new StringBuilder();

            foreach (DictionaryEntry item in dict)
            {
                if (builder.Length > 0)
                    builder.Append("; ");

                builder.Append(XMLConverter.ObjectToString(item.Key, depth - 1));
                builder.Append("=");
                builder.Append(XMLConverter.ObjectToString(item.Value, depth - 1));
            }

            return "{" + builder + "}";
        }
    }
}