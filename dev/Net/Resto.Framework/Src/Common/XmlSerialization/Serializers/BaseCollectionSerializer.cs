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
    public abstract class BaseCollectionSerializer<T, TItem> : BaseReferenceTypeSerializer<T> where T : class, ICollection<TItem>, new()
    {
        private const string ItemTag = "i";

        [NotNull]
        private readonly SerializerWrapper<TItem> itemSerializer;

        protected BaseCollectionSerializer()
        {
            itemSerializer = SerializerWrapper<TItem>.Instance;
        }

        protected abstract bool ByValue { get; }
        protected abstract bool AllowNullItems { get; }

        [CanBeNull]
        public sealed override T DeepClone([CanBeNull] T value, bool byValue, [NotNull] IDeserializationContext context)
        {
            if (value == null)
                return null;

            var clone = new T();

            var cloneByValue = ByValue;
            foreach (var item in value)
            {
                var itemClone = itemSerializer.DeepClone(item, cloneByValue, context);
                clone.Add(itemClone);
            }

            return clone;
        }

        public sealed override void WriteElementContent([NotNull] XmlWriter writer, [NotNull] T value, bool byValue,
            [NotNull] ISerializationContext context, [NotNull] SerializationMetadata metadata)
        {
            if (writer == null)
                throw new ArgumentNullException("writer");
            if (value == null)
                throw new ArgumentNullException("value");
            if (context == null)
                throw new ArgumentNullException("context");


            var serializeByValue = ByValue;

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

        public sealed override T ReadElementContent([NotNull] XmlReader reader, bool byValue, [NotNull] IDeserializationContext context, [NotNull] SerializationMetadata metadata)
        {
            if (reader == null)
                throw new ArgumentNullException("reader");
            if (context == null)
                throw new ArgumentNullException("context");


            var result = new T();

            if (reader.IsEmptyElement)
                return result;

            var deserializeByValue = ByValue;
            var allowNullItems = AllowNullItems;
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
                            LogWrapper.Log.Warn("Null element in collection which does not supports nulls: " + typeof(TItem));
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

        public sealed override string ToDebugString([NotNull] T value, int depth)
        {
            if (value == null)
                throw new ArgumentNullException("value");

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