using System;
using System.Runtime.Serialization;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Ошибка при взвешивании
    /// </summary>
    [Serializable]
    public class ScaleException : RestoException
    {
        public ScaleException()
        {}

        public ScaleException(string message)
            : base(message)
        {}


        public ScaleException(string message, Exception innerException)
            : base(message, innerException)
        {}

        protected ScaleException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {}
    }
}
