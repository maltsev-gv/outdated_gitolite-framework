using System.Xml;

namespace Resto.Framework.Xml
{
    public abstract class AtomConverter : ITypeConverter
    {
        public abstract object Parse(string text);

        public virtual string Format(object value)
        {
            return value.ToString();
        }

        public void WriteElementContent(XmlWriter writer, object value, bool byValue, WriteContext context)
        {
            writer.WriteString(Format(value));
        }

        public object ReadElementContent(XmlReader reader, bool byValue, EntitiesCache context)
        {
            if (reader.IsEmptyElement)
            {
                return Parse("");
            }
            string value = null;
            while (reader.Read())
            {
                XmlNodeType nodeType = reader.NodeType;
                if (nodeType == XmlNodeType.EndElement) break;

                switch (nodeType)
                {
                    case XmlNodeType.Text:
                    case XmlNodeType.CDATA:
                        value += reader.Value;
                        break;
                    case XmlNodeType.Element:
                        throw new ConverterException("Unexpected element in atom field: " + reader.Name + ", value:" + reader.Value);
                }
            }
            return Parse(value ?? string.Empty);
        }

        public virtual string ObjectToString(object value, int depth)
        {
            return Format(value);
        }
    }

}