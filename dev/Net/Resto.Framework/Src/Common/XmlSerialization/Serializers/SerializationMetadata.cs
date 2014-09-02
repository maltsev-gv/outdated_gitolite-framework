using System;
using System.Diagnostics;

using JetBrains.Annotations;

namespace Resto.Framework.Common.XmlSerialization.Serializers
{
    public struct SerializationMetadata
    {
        #region Fields
        [CanBeNull]
        private readonly Type defaultCollectionItemType;
        #endregion

        #region Ctor
        internal SerializationMetadata([NotNull] Type defaultCollectionItemType)
        {
            Debug.Assert(defaultCollectionItemType != null);

            this.defaultCollectionItemType = defaultCollectionItemType;
        }

        internal static SerializationMetadata Empty
        {
            get { return new SerializationMetadata(); }
        }
        #endregion

        #region Props
        internal bool IsDefaultCollectionItemType
        {
            get { return defaultCollectionItemType != null; }
        }

        [NotNull]
        internal Type DefaultCollectionItemType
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