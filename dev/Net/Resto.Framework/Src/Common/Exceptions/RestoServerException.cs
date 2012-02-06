using System;

namespace Resto.Framework.Common
{
    [Serializable]
    public sealed class RestoServerException : RestoException
    {
        public RestoServerException()
        {
        }

        public RestoServerException(string message) : base(message)
        {
        }

        public RestoServerException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}