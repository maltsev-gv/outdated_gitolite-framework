using System;
using System.Xml;
using JetBrains.Annotations;
using Resto.Framework.Common.XmlSerialization.DeserializationContexts;
using Resto.Framework.Common.XmlSerialization.SerializationContexts;

namespace Resto.Framework.Common.XmlSerialization.Serializers
{
    public abstract class BaseReferenceTypeSerializer<T> : BaseSerializer<T> where T : class
    {
        public sealed override void WriteElement([NotNull] string name, [NotNull] XmlWriter writer, [NotNull] Type type, [CanBeNull] T value, bool byValue,
            [NotNull] ISerializationContext context, [NotNull] SerializationMetadata metadata)
        {
            if (name == null)
                throw new ArgumentNullException("name");
            if (writer == null)
                throw new ArgumentNullException("writer");
            if (context == null)
                throw new ArgumentNullException("context");


            writer.WriteStartElement(name);
            if (value == null)
            {
                WriteNullValue(writer);
            }
            else
            {
                if (type != typeof(T))
                    WriteTypeAttribute(writer, typeof(T));

                WriteElementContent(writer, value, byValue, context, metadata);
            }
            writer.WriteEndElement();
        }

        [CanBeNull]
        public sealed override T ReadElement([NotNull] XmlReader reader, bool byValue, [NotNull] IDeserializationContext context, [NotNull] SerializationMetadata metadata)
        {
            if (reader == null)
                throw new ArgumentNullException("reader");
            if (context == null)
                throw new ArgumentNullException("context");


            return IsNullValue(reader) ? null : ReadElementContent(reader, byValue, context, metadata);
        }
    }
}