using System.Xml;

namespace Resto.Framework.Xml
{
    public interface ITypeConverter
    {
        void WriteElementContent(XmlWriter writer, object value, bool byValue, WriteContext context);

        object ReadElementContent(XmlReader reader, bool byValue, EntitiesCache context);

        string ObjectToString(object value, int depth);
    }

}