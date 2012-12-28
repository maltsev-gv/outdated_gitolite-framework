using System;
using System.Xml;
using JetBrains.Annotations;
using Resto.Framework.Common.XmlSerialization.DeserializationContexts;
using Resto.Framework.Common.XmlSerialization.SerializationContexts;

namespace Resto.Framework.Common.XmlSerialization.Serializers
{
    public abstract class BaseSerializer<T> : Serializer, ISerializer<T>
    {
        #region Implementation of ISerializer
        public object DeepClone(object value, bool byValue, [NotNull] IDeserializationContext context)
        {
            if (context == null)
                throw new ArgumentNullException("context");

            return DeepClone((T)value, byValue, context);
        }

        public void WriteObjectToElement([NotNull] string name, [NotNull] XmlWriter writer, [NotNull] Type type, [CanBeNull] object value, bool byValue,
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


            if (value == null)
            {
                WriteElement(name, writer, type, default(T), byValue, context, metadata);
                return;
            }

            T typedValue;
            try
            {
                typedValue = (T)value;
            }
            catch (InvalidCastException e)
            {
                throw new ArgumentException(string.Format("Type of value ({0}) must be equal to serializer generic type ({1})", value.GetType(), typeof(T)), "value", e);
            }

            WriteElement(name, writer, type, typedValue, byValue, context, metadata);
        }

        [NotNull]
        public object ReadObjectContentFromElement([NotNull] XmlReader reader, bool byValue, [NotNull] IDeserializationContext context, [NotNull] SerializationMetadata metadata)
        {
            if (reader == null)
                throw new ArgumentNullException("reader");
            if (context == null)
                throw new ArgumentNullException("context");

            return ReadElementContent(reader, byValue, context, metadata);
        }

        [NotNull]
        [Pure]
        public string ObjectToDebugString([NotNull] object value, int depth)
        {
            if (value == null)
                throw new ArgumentNullException("value");

            return ToDebugString((T)value, depth);
        }
        #endregion

        #region Implementation of ISerializer<T>
        public abstract T DeepClone(T value, bool byValue, [NotNull] IDeserializationContext context);

        public abstract void WriteElement([NotNull] string name, [NotNull] XmlWriter writer, [NotNull] Type type, T value, bool byValue,
            [NotNull] ISerializationContext context, [NotNull] SerializationMetadata metadata);
        public abstract void WriteElementContent([NotNull] XmlWriter writer, T value, bool byValue,
            [NotNull] ISerializationContext context, [NotNull] SerializationMetadata metadata);
        public abstract T ReadElement([NotNull] XmlReader reader, bool byValue, [NotNull] IDeserializationContext context, [NotNull] SerializationMetadata metadata);
        public abstract T ReadElementContent([NotNull] XmlReader reader, bool byValue, [NotNull] IDeserializationContext context, [NotNull] SerializationMetadata metadata);

        [NotNull]
        [Pure]
        public abstract string ToDebugString(T value, int depth);
        #endregion
    }
}