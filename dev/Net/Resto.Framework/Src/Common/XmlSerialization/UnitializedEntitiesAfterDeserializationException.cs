using System;

namespace Resto.Framework.Common.XmlSerialization
{
    public sealed class UnitializedEntitiesAfterDeserializationException : Exception
    {
        public UnitializedEntitiesAfterDeserializationException()
        {}

        public UnitializedEntitiesAfterDeserializationException(string message)
            : base(message)
        {}

        public UnitializedEntitiesAfterDeserializationException(string message, Exception innerException)
            : base(message, innerException)
        {}
    }
}