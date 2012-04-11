using System;
using System.Xml;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public interface ITypeConverter
    {
        void WriteElementContent(XmlWriter writer, object value, bool byValue, IWriteContext context);

        object ReadElementContent(XmlReader reader, bool byValue, EntitiesCache context);

        string ObjectToString(object value, int depth);
    }
}