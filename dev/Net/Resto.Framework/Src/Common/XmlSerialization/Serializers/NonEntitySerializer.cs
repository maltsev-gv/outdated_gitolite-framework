using System;
using System.Xml;
using JetBrains.Annotations;
using Resto.Framework.Common.XmlSerialization.DeserializationContexts;
using Resto.Framework.Common.XmlSerialization.SerializationContexts;
using Resto.Framework.Data;

namespace Resto.Framework.Common.XmlSerialization.Serializers
{
    public sealed class NonEntitySerializer<T> : BaseCompoundSerializer<T> where T : class
    {
        public NonEntitySerializer()
        {
            if (typeof(Entity).IsAssignableFrom(typeof(T)))
                throw new SerializerException(string.Format("Type {0} cannot derive from Entity", typeof(T)));
        }

        [CanBeNull]
        public override T DeepClone([CanBeNull] T value, bool byValue, [NotNull] IDeserializationContext context)
        {
            if (context == null)
                throw new ArgumentNullException("context");

            if (value == null)
                return null;


            var clone = CreateInstance();
            DeepCopyFields(value, clone, context);
            return clone;
        }

        public override void WriteElementContent([NotNull] XmlWriter writer, [NotNull] T value, bool byValue,
            [NotNull] ISerializationContext context, [NotNull] SerializationMetadata metadata)
        {
            if (writer == null)
                throw new ArgumentNullException("writer");
            if (value == null)
                throw new ArgumentNullException("value");
            if (context == null)
                throw new ArgumentNullException("context");


            WriteFields(writer, value, context);
        }

        [NotNull]
        public override T ReadElementContent([NotNull] XmlReader reader, bool byValue, [NotNull] IDeserializationContext context, [NotNull] SerializationMetadata metadata)
        {
            if (reader == null)
                throw new ArgumentNullException("reader");
            if (context == null)
                throw new ArgumentNullException("context");

            
            var result = CreateInstance();
            ReadFields(reader, result, context);
            return result;
        }
    }
}