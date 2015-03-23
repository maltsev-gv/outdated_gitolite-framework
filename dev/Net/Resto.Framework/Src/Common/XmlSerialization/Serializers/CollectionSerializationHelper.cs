using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using JetBrains.Annotations;
using Resto.Framework.Common.XmlSerialization.DeserializationContexts;
using Resto.Framework.Common.XmlSerialization.SerializationContexts;
using Resto.Framework.Common.XmlSerialization.Serializers.Wrappers;

namespace Resto.Framework.Common.XmlSerialization.Serializers
{
    internal static class CollectionSerializationHelper
    {
        private const string ItemTag = "i";

        public static void WriteElementContent<TCollection, TItem>([NotNull] XmlWriter writer, [NotNull] TCollection value, bool serializeByValue,
           [NotNull] ISerializationContext context, SerializationMetadata metadata, [NotNull] SerializerWrapper<TItem> itemSerializer)
            where TCollection : IEnumerable<TItem>
        {
            if (writer == null)
                throw new ArgumentNullException("writer");
            if (value == null)
                throw new ArgumentNullException("value");
            if (context == null)
                throw new ArgumentNullException("context");
            if (itemSerializer == null)
                throw new ArgumentNullException("itemSerializer");


            if (metadata.IsDefaultCollectionItemType)
            {
                var defaultItemType = metadata.DefaultCollectionItemType;

                foreach (var item in value)
                    itemSerializer.WriteElement(ItemTag, writer, defaultItemType, item, serializeByValue, context, SerializationMetadata.Empty);
            }
            else
            {
                foreach (var item in value)
                    itemSerializer.WriteElement(ItemTag, writer, item, serializeByValue, context, SerializationMetadata.Empty);
            }
        }

        public static TCollection ReadElementContent<TCollection, TItem>([NotNull] XmlReader reader, bool deserializeByValue,
            [NotNull] IDeserializationContext context, SerializationMetadata metadata, [NotNull] SerializerWrapper<TItem> itemSerializer, bool allowNullItems)
            where TCollection : class, ICollection<TItem>, new()
        {
            if (reader == null)
                throw new ArgumentNullException("reader");
            if (context == null)
                throw new ArgumentNullException("context");
            if (itemSerializer == null)
                throw new ArgumentNullException("itemSerializer");


            var result = new TCollection();

            if (reader.IsEmptyElement)
                return result;

            var defaultItemType = metadata.IsDefaultCollectionItemType ? metadata.DefaultCollectionItemType : null;

            while (reader.Read())
            {
                switch (reader.NodeType)
                {
                    case XmlNodeType.Element:
                        if (!ItemTag.Equals(reader.Name))
                            throw new SerializerException("Collection item element must be named <" + ItemTag + ">, not " + reader.Name);

                        var item = defaultItemType == null
                            ? itemSerializer.ReadElement(reader, deserializeByValue, context, SerializationMetadata.Empty)
                            : itemSerializer.ReadElement(reader, defaultItemType, deserializeByValue, context, SerializationMetadata.Empty);

                        // ReSharper disable CompareNonConstrainedGenericWithNull
                        if (!allowNullItems && item == null)
                        // ReSharper restore CompareNonConstrainedGenericWithNull
                        {
                            Serializer.LogWrapper.Log.Warn("Null element in collection which does not supports nulls: " + typeof(TItem));
                        }
                        else
                        {
                            result.Add(item);
                        }
                        break;

                    case XmlNodeType.EndElement:
                        return result;
                }
            }

            throw new SerializerException("Unexpected end of data");
        }

        public static string ToDebugString<TCollection, TItem>([NotNull] TCollection value, int depth, [NotNull] SerializerWrapper<TItem> itemSerializer)
            where TCollection : ICollection<TItem>
        {
            if (value == null)
                throw new ArgumentNullException("value");
            if (itemSerializer == null)
                throw new ArgumentNullException("itemSerializer");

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
    }
}
