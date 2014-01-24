using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

using JetBrains.Annotations;

using Resto.Framework.Common.XmlSerialization.DeserializationContexts;
using Resto.Framework.Common.XmlSerialization.SerializationContexts;
using Resto.Framework.Common.XmlSerialization.Serializers.Wrappers;

namespace Resto.Framework.Common.XmlSerialization.Serializers
{
    public sealed class ImmutableSingleValueOptimizedListSerializer<TItem> : BaseSerializer<ImmutableSingleValueOptimizedList<TItem>>
        where TItem : class
    {
        private const string ItemTag = "i";

        [NotNull]
        private readonly SerializerWrapper<TItem> itemSerializer;

        public ImmutableSingleValueOptimizedListSerializer()
        {
            itemSerializer = SerializerWrapper<TItem>.Instance;
        }

        #region Implementation of ISerializer<T>
        public override ImmutableSingleValueOptimizedList<TItem> DeepClone(ImmutableSingleValueOptimizedList<TItem> value, bool byValue, IDeserializationContext context)
        {
            return new ImmutableSingleValueOptimizedList<TItem>(value.Select(item => itemSerializer.DeepClone(item, false, context)));
        }

        public override void WriteElement([NotNull] string name, [NotNull] XmlWriter writer, [NotNull] Type type,
            ImmutableSingleValueOptimizedList<TItem> value, bool byValue,
            [NotNull] ISerializationContext context, SerializationMetadata metadata)
        {
            if (name == null)
                throw new ArgumentNullException("name");
            if (writer == null)
                throw new ArgumentNullException("writer");

            writer.WriteStartElement(name);

            if (type != typeof(ImmutableSingleValueOptimizedList<TItem>))
                WriteTypeAttribute(writer, typeof(ImmutableSingleValueOptimizedList<TItem>));

            WriteElementContent(writer, value, byValue, context, metadata);

            writer.WriteEndElement();
        }

        public override void WriteElementContent([NotNull] XmlWriter writer, ImmutableSingleValueOptimizedList<TItem> value, bool byValue,
            [NotNull] ISerializationContext context, SerializationMetadata metadata)
        {
            if (writer == null)
                throw new ArgumentNullException("writer");
            if (context == null)
                throw new ArgumentNullException("context");


            if (metadata.IsDefaultCollectionItemType)
            {
                var defaultItemType = metadata.DefaultCollectionItemType;

                foreach (var item in value)
                    itemSerializer.WriteElement(ItemTag, writer, defaultItemType, item, false, context, SerializationMetadata.Empty);
            }
            else
            {
                foreach (var item in value)
                    itemSerializer.WriteElement(ItemTag, writer, item, false, context, SerializationMetadata.Empty);
            }
        }

        public override ImmutableSingleValueOptimizedList<TItem> ReadElement([NotNull] XmlReader reader, bool byValue, [NotNull] IDeserializationContext context, SerializationMetadata metadata)
        {
            if (reader == null)
                throw new ArgumentNullException("reader");

            return IsNullValue(reader) ? new ImmutableSingleValueOptimizedList<TItem>() : ReadElementContent(reader, byValue, context, metadata);
        }

        public override ImmutableSingleValueOptimizedList<TItem> ReadElementContent([NotNull] XmlReader reader, bool byValue,
            [NotNull] IDeserializationContext context, SerializationMetadata metadata)
        {
            if (reader == null)
                throw new ArgumentNullException("reader");
            if (context == null)
                throw new ArgumentNullException("context");


            if (reader.IsEmptyElement)
                return new ImmutableSingleValueOptimizedList<TItem>();

            var items = new List<TItem>();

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
                        return new ImmutableSingleValueOptimizedList<TItem>(items);
                }
            }

            throw new SerializerException("Unexpected end of data");
        }

        public override string ToDebugString(ImmutableSingleValueOptimizedList<TItem> value, int depth)
        {
            if (depth == 0)
                return "[..." + value.Count + "]";

            var builder = new StringBuilder();

            var childDepth = depth - 1;
            foreach (var item in value)
            {
                if (builder.Length > 0)
                    builder.Append(", ");

                builder.Append(itemSerializer.ToDebugString(item, childDepth));
            }

            return "[" + builder + "]";
        }
        #endregion
    }
}