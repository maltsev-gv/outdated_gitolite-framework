using System;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public sealed class ConverterException : Exception
    {
        public ConverterException()
        {}

        public ConverterException(string message)
            : base(message)
        {}

        public ConverterException(string message, Exception innerException)
            : base(message, innerException)
        {}
    }
}