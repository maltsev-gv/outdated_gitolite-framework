using System;
using System.Collections;
using System.Reflection;
using System.Text;
using System.Xml;
using Resto.Framework.Common;

namespace Resto.Framework.Xml
{
    public class DictionaryConverter : ITypeConverter
    {
        private static readonly LogWrapper logWrapper = new LogWrapper(typeof(DictionaryConverter));

        private const string KEY_TAG = "k";
        private const string VAL_TAG = "v";

        private readonly Type dictionaryType;
        private readonly Type keysType;
        private readonly Type valuesType;

        public DictionaryConverter(Type dictionaryType)
        {
            if (!IsDictionary(dictionaryType))
            {
                throw new ArgumentException("Type is not a dictionary");
            }

            Type genericType = dictionaryType;
            while (!genericType.IsGenericType && genericType.BaseType != null)
            {
                genericType = genericType.BaseType;
            }
            if (!genericType.IsGenericType)
            {
                throw new ArgumentException("Dictionary must be generic");    
            }

            Type[] args = genericType.GetGenericArguments();
            if (args.Length < 2)
            {
                throw new ArgumentException("Not enough type arguments");
            }
            this.dictionaryType = dictionaryType;
            keysType = args[0];
            valuesType = args[1];

            ConstructorInfo cons = dictionaryType.GetConstructor(new Type[0]);
            if (cons == null) throw new ArgumentException();
        }

        public static bool IsDictionary(Type type)
        {
            return typeof(IDictionary).IsAssignableFrom(type);
        }

        public void WriteElementContent(XmlWriter writer, object value, bool byValue, WriteContext context)
        {
            IDictionary dict = (IDictionary)value;
            IDictionaryEnumerator en = dict.GetEnumerator();

            while (en.MoveNext())
            {
                XMLConverter.WriteObjectElement(KEY_TAG, keysType, en.Key, writer, false, context);
                XMLConverter.WriteObjectElement(VAL_TAG, valuesType, en.Value, writer, false, context);
            }
        }

        public object ReadElementContent(XmlReader reader, bool byValue, EntitiesCache context)
        {
            object value = Activator.CreateInstance(dictionaryType, true);
            IDictionary dict = (IDictionary)value;

            if (reader.IsEmptyElement) return dict;

            while (reader.Read())
            {
                switch (reader.NodeType)
                {
                    case XmlNodeType.Element:
                        if (reader.Name != KEY_TAG)
                            throw new ConverterException("Dictionary key element should be named <" + KEY_TAG + ">, not " + reader.Name);
                        object keyItem = XMLConverter.ParseElement(keysType, reader, context, false);
                        object valueItem = ReadValue(reader, context);
                        if (keyItem != null)
                        {
                            if (dict.Contains(keyItem))
                            {
                                logWrapper.Log.WarnFormat(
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
                            logWrapper.Log.Warn("Null key in dictionary: " + keysType);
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
                        if (reader.Name != VAL_TAG)
                        {
                            throw new ConverterException("Dictionary value element should be named <" + VAL_TAG + ">, not " + reader.Name);
                        }

                        return XMLConverter.ParseElement(valuesType, reader, context, false);

                    case XmlNodeType.EndElement:
                        throw new ConverterException("Cannot read dictionary value: unexpected close tag");
                }
            }
            throw new ConverterException("Unexpected end of data");
        }

        public string ObjectToString(object value, int depth)
        {
            IDictionary dict = (IDictionary)value;

            if (depth == 0)
            {
                return "{..." + dict.Count + "}";
            }
            StringBuilder builder = new StringBuilder();

            IDictionaryEnumerator en = dict.GetEnumerator();

            while (en.MoveNext())
            {
                if (builder.Length > 0) builder.Append("; ");
                builder.Append(XMLConverter.ObjectToString(en.Key, depth - 1));
                builder.Append("=");
                builder.Append(XMLConverter.ObjectToString(en.Value, depth - 1));
            }

            return "{" + builder + "}";
        }
    }

}