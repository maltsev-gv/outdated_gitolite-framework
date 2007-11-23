using System;

namespace Resto.Framework.Common
{
    public class RestoException : Exception
    {
        public RestoException()
        {
        }

        public RestoException(string message) : base(message)
        {
        }


        public RestoException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
