using System;

namespace Resto.Framework.Common.XmlSerialization
{
    public sealed class SerializerException : Exception
    {
        public SerializerException()
        {}

        public SerializerException(string message)
            : base(message)
        {}

        public SerializerException(string message, Exception innerException)
            : base(message, innerException)
        {}
    }
}