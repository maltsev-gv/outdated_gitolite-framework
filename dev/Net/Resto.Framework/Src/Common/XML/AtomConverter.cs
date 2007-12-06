using System.Text;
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

        public void WriteElementContent(XmlTextWriter writer, object value, bool byValue, WriteContext context)
        {
            writer.WriteString(Format(value));
        }

        public object ReadElementContent(XmlTextReader reader, bool byValue, EntitiesCache context)
        {
            if (reader.IsEmptyElement)
            {
                return Parse("");
            }
            StringBuilder sb = new StringBuilder();
            while (reader.Read() && reader.NodeType != XmlNodeType.EndElement)
            {
                switch (reader.NodeType)
                {
                    case XmlNodeType.Text:
                    case XmlNodeType.CDATA:
                        sb.Append(reader.Value);
                        break;
                    case XmlNodeType.Element:
                        throw new ConverterException("Unexpected element in atom field: " + reader.Name + ", value:" + reader.Value);
                }
            }
            return Parse(sb.ToString());
        }

        public virtual string ObjectToString(object value, int depth)
        {
            return Format(value);
        }
    }

}