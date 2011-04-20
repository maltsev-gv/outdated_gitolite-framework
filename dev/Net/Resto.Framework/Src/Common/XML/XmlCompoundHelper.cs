using System;
using System.Collections.Generic;
using System.Xml;
using Resto.Framework.Common;
using log4net.Core;

namespace Resto.Framework.Xml
{
    public class XmlCompoundHelper
    {
        private static readonly LogWrapper logWrapper = new LogWrapper(typeof(XmlCompoundHelper));

        private readonly string description;
        private readonly List<string> names = new List<string>();
        private readonly List<Type> types = new List<Type>();
        private readonly Dictionary<string, int> nameToIndex = new Dictionary<string, int>();
        private readonly HashSet<string> optionalElements = new HashSet<string>();
        private readonly HashSet<string> notNullElements = new HashSet<string>();


        public XmlCompoundHelper(string description)
        {
            this.description = description;
        }

        public void AddElement(string name, Type type)
        {
            nameToIndex[name] = names.Count;
            names.Add(name);
            types.Add(type);
        }

        public void AddOptionalElement(string name)
        {
            optionalElements.Add(name);
        }

        public void AddNotNullElement(string name)
        {
            notNullElements.Add(name);
        }

        public int Count
        {
            get { return names.Count; }
        }

        public void Write(XmlWriter writer, object[] values, bool byValue, WriteContext context)
        {
            if (Count != values.Length)
            {
                throw new ConverterException("Illegal count of values: " + Count + " != " + values.Length + ". " + description);
            }

            for (int i = 0; i < Count; i++)
            {
                object value = values[i];
                Type type = types[i];
                string name = names[i];
                if (value != null)
                {
                    XMLConverter.WriteObjectElement(name, type, value, writer, false, context);
                }
            }
        }

        public void Read(XmlReader reader, EntitiesCache context, object[] values)
        {
            //bool[] valuesRead = new bool[Count];

            if (reader.IsEmptyElement)
            {
                return;
            }

            reader.Read();
            while (reader.NodeType != XmlNodeType.None)
            {
                switch (reader.NodeType)
                {
                    case XmlNodeType.Element:
                        //parsing field value
                        string elementName = reader.Name;
                        if (!nameToIndex.ContainsKey(elementName))
                        {
                            //Для обратной совместимости игнорируем незнакомые поля
                            if (logWrapper.Log.Logger.IsEnabledFor(Level.Trace))
                            {
                                logWrapper.Log.Logger.Log(typeof(XmlCompoundHelper), Level.Trace, "Unknown field " + elementName + ". " + description, null);
                            }
                            reader.Skip();
                            continue;
                        }
                        int index = nameToIndex[elementName];
                        Type type = types[index];

                        object value = XMLConverter.ParseElement(type, reader, context, false);
                        if (value != null || !notNullElements.Contains(elementName))
                        {
                            values[index] = value;
                        }
                        else if (!optionalElements.Contains(elementName))
                        {
                            //Should be exception here, but current DB has some incorrect data
                            logWrapper.Log.Warn("Null value in not-null field: " + reader.Name + ". " + description);
                        }
                        //valuesRead[index] = true;
                        reader.Read();
                        break;

                    case XmlNodeType.EndElement:
                        return;

                    default:
                        reader.Read();
                        break;
                }
            }
            throw new ConverterException("Unexpected end of data. " + description);
        }
    }

}