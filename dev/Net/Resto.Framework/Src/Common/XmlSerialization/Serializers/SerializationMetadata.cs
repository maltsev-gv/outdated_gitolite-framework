using System;
using System.Diagnostics;

using JetBrains.Annotations;

namespace Resto.Framework.Common.XmlSerialization.Serializers
{
    public sealed class SerializationMetadata
    {
        #region Fields
        [CanBeNull]
        private readonly Type defaultCollectionItemType;
        #endregion

        #region Ctors
        private SerializationMetadata()
        {}

        private SerializationMetadata([NotNull] Type defaultCollectionItemType)
        {
            Debug.Assert(defaultCollectionItemType != null);

            this.defaultCollectionItemType = defaultCollectionItemType;
        }
        #endregion

        #region Factory
        private static readonly SerializationMetadata empty = new SerializationMetadata();

        public static SerializationMetadata Empty
        {
            get { return empty; }
        }

        private static readonly ThreadSafeCache<Type, SerializationMetadata> defaultCollectionItemTypeMetadataCache =
            new ThreadSafeCache<Type, SerializationMetadata>(type => new SerializationMetadata(type));
        
        [NotNull]
        public static SerializationMetadata GetDefaultCollectionItemTypeMetadata([NotNull] Type defaultCollectionItemType)
        {
            if (defaultCollectionItemType == null)
                throw new ArgumentNullException("defaultCollectionItemType");

            return defaultCollectionItemTypeMetadataCache[defaultCollectionItemType];
        }
        #endregion

        #region Props
        public bool IsDefaultCollectionItemType
        {
            get { return defaultCollectionItemType != null; }
        }

        [NotNull]
        public Type DefaultCollectionItemType
        {
            get
            {
                if (!IsDefaultCollectionItemType)
                    throw new InvalidOperationException();

                Debug.Assert(defaultCollectionItemType != null);
                return defaultCollectionItemType;
            }
        }
        #endregion
    }
}