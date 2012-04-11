using System;
using System.Xml;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public abstract class AtomConverter : ITypeConverter
    {
        protected static readonly System.Globalization.NumberFormatInfo NumberFormatInfo;

        static AtomConverter()
        {
            var ci = System.Globalization.CultureInfo.InstalledUICulture;
            NumberFormatInfo = (System.Globalization.NumberFormatInfo)ci.NumberFormat.Clone();
            NumberFormatInfo.NumberDecimalSeparator = ".";
        }

        protected abstract object Parse(string text);

        protected virtual string Format(object value)
        {
            return value.ToString();
        }

        public void WriteElementContent(XmlWriter writer, object value, bool byValue, IWriteContext context)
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
                var nodeType = reader.NodeType;
                if (nodeType == XmlNodeType.EndElement)
                    break;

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