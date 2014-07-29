using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

namespace Resto.Framework.Common.XmlSerialization
{
    public sealed class UninitializedEntitiesAfterDeserializationException : Exception
    {
        private readonly List<Pair<Guid, Type>> uninitializedEntities;

        [NotNull]
        public IEnumerable<Pair<Guid, Type>> UninitializedEntities
        {
            get { return uninitializedEntities; }
        }

        public UninitializedEntitiesAfterDeserializationException([NotNull] IEnumerable<Pair<Guid, Type>> uninitializedEntities)
        {
            if (uninitializedEntities == null)
                throw new ArgumentNullException("uninitializedEntities");

            this.uninitializedEntities = uninitializedEntities.ToList();
        }

        public UninitializedEntitiesAfterDeserializationException(string message)
            : base(message)
        {}

        public UninitializedEntitiesAfterDeserializationException(string message, Exception innerException)
            : base(message, innerException)
        {}
    }
}