using System.Xml;

namespace Resto.Framework.Xml
{
    public interface ITypeConverter
    {
        void WriteElementContent(XmlTextWriter writer, object value, bool byValue, WriteContext context);

        object ReadElementContent(XmlTextReader reader, bool byValue, EntitiesCache context);

        string ObjectToString(object value, int depth);
    }

}