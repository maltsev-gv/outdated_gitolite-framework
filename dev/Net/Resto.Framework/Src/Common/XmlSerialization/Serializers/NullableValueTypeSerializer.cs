using System;
using System.Diagnostics;
using System.Xml;
using JetBrains.Annotations;
using Resto.Framework.Common.XmlSerialization.DeserializationContexts;
using Resto.Framework.Common.XmlSerialization.SerializationContexts;

namespace Resto.Framework.Common.XmlSerialization.Serializers
{
    public sealed class NullableValueTypeSerializer<T> : BaseSerializer<T?> where T : struct
    {
        [NotNull]
        private readonly ISerializer<T> serializer;

        public NullableValueTypeSerializer([NotNull] ISerializer<T> serializer)
        {
            if (serializer == null)
                throw new ArgumentNullException("serializer");

            this.serializer = serializer;
        }

        #region Methods
        public override T? DeepClone(T? value, bool byValue, [NotNull] IDeserializationContext context)
        {
            return value;
        }

        public override void WriteElement([NotNull] string name, [NotNull] XmlWriter writer, [NotNull] Type type, [CanBeNull] T? value, bool byValue,
            [NotNull] ISerializationContext context, [NotNull] SerializationMetadata metadata)
        {
            if (name == null)
                throw new ArgumentNullException("name");
            if (writer == null)
                throw new ArgumentNullException("writer");
            if (type == null)
                throw new ArgumentNullException("type");
            if (context == null)
                throw new ArgumentNullException("context");

            
            writer.WriteStartElement(name);
            if (!value.HasValue)
            {
                WriteNullValue(writer);
            }
            else
            {
                Debug.Assert(type == typeof(T?));

                serializer.WriteElementContent(writer, value.Value, byValue, context, SerializationMetadata.Empty);
            }
            writer.WriteEndElement();
        }

        public override void WriteElementContent([NotNull] XmlWriter writer, [NotNull] T? value, bool byValue,
            [NotNull] ISerializationContext context, [NotNull] SerializationMetadata metadata)
        {
            if (writer == null)
                throw new ArgumentNullException("writer");
            if (value == null)
                throw new ArgumentNullException("value");
            if (context == null)
                throw new ArgumentNullException("context");

            
            serializer.WriteElementContent(writer, value.Value, byValue, context, SerializationMetadata.Empty);
        }

        [CanBeNull]
        public override T? ReadElement([NotNull] XmlReader reader, bool byValue, [NotNull] IDeserializationContext context, [NotNull] SerializationMetadata metadata)
        {
            if (reader == null)
                throw new ArgumentNullException("reader");
            if (context == null)
                throw new ArgumentNullException("context");


            if (IsNullValue(reader))
                return null;

            return serializer.ReadElementContent(reader, byValue, context, SerializationMetadata.Empty);
        }

        [NotNull]
        public override T? ReadElementContent([NotNull] XmlReader reader, bool byValue, [NotNull] IDeserializationContext context, [NotNull] SerializationMetadata metadata)
        {
            if (reader == null)
                throw new ArgumentNullException("reader");
            if (context == null)
                throw new ArgumentNullException("context");


            return serializer.ReadElementContent(reader, byValue, context, SerializationMetadata.Empty);
        }

        [NotNull]
        public override string ToDebugString([NotNull] T? value, int depth)
        {
            if (value == null)
                throw new ArgumentNullException("value");


            return serializer.ToDebugString(value.Value, depth);
        }
        #endregion
    }
}