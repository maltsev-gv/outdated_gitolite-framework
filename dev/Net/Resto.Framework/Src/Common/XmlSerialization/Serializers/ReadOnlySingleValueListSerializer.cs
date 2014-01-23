using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Xml;

using JetBrains.Annotations;

using Resto.Framework.Common.XmlSerialization.DeserializationContexts;
using Resto.Framework.Common.XmlSerialization.SerializationContexts;
using Resto.Framework.Common.XmlSerialization.Serializers.Wrappers;

namespace Resto.Framework.Common.XmlSerialization.Serializers
{
    public sealed class ReadOnlySingleValueListSerializer<TItem> : BaseReferenceTypeSerializer<ReadOnlySingleValueList<TItem>>
    {
        private const string ItemTag = "i";

        [NotNull]
        private readonly SerializerWrapper<TItem> itemSerializer;

        public ReadOnlySingleValueListSerializer()
        {
            itemSerializer = SerializerWrapper<TItem>.Instance;
        }

        public override ReadOnlySingleValueList<TItem> DeepClone([CanBeNull] ReadOnlySingleValueList<TItem> value, bool byValue, [NotNull] IDeserializationContext context)
        {
            if (value == null)
                return null;

            return new ReadOnlySingleValueList<TItem>(itemSerializer.DeepClone(value.Single(), false, context));
        }

        public override void WriteElementContent([NotNull] XmlWriter writer, [NotNull] ReadOnlySingleValueList<TItem> value, bool byValue,
            [NotNull] ISerializationContext context, SerializationMetadata metadata)
        {
            if (writer == null)
                throw new ArgumentNullException("writer");
            if (value == null)
                throw new ArgumentNullException("value");
            if (context == null)
                throw new ArgumentNullException("context");

            if (metadata.IsDefaultCollectionItemType)
                itemSerializer.WriteElement(ItemTag, writer, metadata.DefaultCollectionItemType, value.Single(), false, context, SerializationMetadata.Empty);
            else
                itemSerializer.WriteElement(ItemTag, writer, value.Single(), false, context, SerializationMetadata.Empty);
        }

        public override ReadOnlySingleValueList<TItem> ReadElementContent([NotNull] XmlReader reader, bool byValue, [NotNull] IDeserializationContext context, SerializationMetadata metadata)
        {
            if (reader == null)
                throw new ArgumentNullException("reader");
            if (context == null)
                throw new ArgumentNullException("context");

            var items = new List<TItem>();

            if (reader.IsEmptyElement)
                throw new SerializerException("Unexpected end of data: ReadOnlySingleValueList cannot be empty");

            var defaultItemType = metadata.IsDefaultCollectionItemType ? metadata.DefaultCollectionItemType : null;

            while (reader.Read())
            {
                switch (reader.NodeType)
                {
                    case XmlNodeType.Element:
                        if (!ItemTag.Equals(reader.Name))
                            throw new SerializerException("Collection item element must be named <" + ItemTag + ">, not " + reader.Name);

                        var item = defaultItemType == null
                            ? itemSerializer.ReadElement(reader, false, context, SerializationMetadata.Empty)
                            : itemSerializer.ReadElement(reader, defaultItemType, false, context, SerializationMetadata.Empty);
                        
                            items.Add(item);
                        break;

                    case XmlNodeType.EndElement:
                        if (items.Count == 0)
                            throw new SerializerException("Unexpected end of data: ReadOnlySingleValueList cannot be empty");
                        if (items.Count > 1)
                            throw new SerializationException(string.Format("Too much items ({0}): ReadOnlySingleValueList must contains one item", items.Count));

                        return new ReadOnlySingleValueList<TItem>(items[0]);
                }
            }

            throw new SerializerException("Unexpected end of data");
        }

        public override string ToDebugString([NotNull] ReadOnlySingleValueList<TItem> value, int depth)
        {
            if (value == null)
                throw new ArgumentNullException("value");

            if (depth == 0)
                return "[..." + value.Count + "]";

            return "[" + itemSerializer.ToDebugString(value.Single(), depth - 1) + "]";
        }
    }
}