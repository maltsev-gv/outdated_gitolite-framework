using System;
using System.Collections.Generic;

namespace Resto.Framework.Common.XmlSerialization
{
    public sealed class UninitializedEntitiesAfterDeserializationException : Exception
    {
        private readonly IEnumerable<Pair<Guid, Type>> uninitializedEntities;

        public IEnumerable<Pair<Guid, Type>> UninitializedEntities
        {
            get { return uninitializedEntities; }
        }

        public UninitializedEntitiesAfterDeserializationException(IEnumerable<Pair<Guid, Type>> uninitializedEntities)
        {
            this.uninitializedEntities = uninitializedEntities;
        }

        public UninitializedEntitiesAfterDeserializationException(string message)
            : base(message)
        {}

        public UninitializedEntitiesAfterDeserializationException(string message, Exception innerException)
            : base(message, innerException)
        {}
    }
}