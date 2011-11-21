using System;
using System.Runtime.Serialization;

namespace Resto.Framework.Common
{
    [Serializable]
    public class IllegalStateException : RestoException
    {
        public IllegalStateException()
        {
        }

        public IllegalStateException(string message) : base(message)
        {
        }

        public IllegalStateException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected IllegalStateException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }

    [Serializable]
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

        protected RestoException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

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

    [Serializable]
    public sealed class RestoRemoteCallException : Exception
    {
        #region Constructors

        public RestoRemoteCallException()
        {
        }

        public RestoRemoteCallException(string message, string originalMessage) : base(message)
        {
            this.originalMessage = originalMessage;
        }


        public RestoRemoteCallException(string message, Exception innerException, string originalMessage)
            : base(message, innerException)
        {
            this.originalMessage = originalMessage;
        }

        protected RestoRemoteCallException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        #endregion

        #region Properties

        public string OriginalMessage
        {
            get { return originalMessage; }
        }

        public bool IsWarning{get; set;}

        #endregion

        #region Data Members

        private readonly string originalMessage;

        #endregion
    }


    /// <summary>
    /// Не настроена карта приготовления блюда
    /// </summary>
    [Serializable]
    public class CookingPlaceTypeNotConfiguredException : RestoException
    {
        public CookingPlaceTypeNotConfiguredException()
        {
        }

        public CookingPlaceTypeNotConfiguredException(string message)
            : base(message)
        {
        }


        public CookingPlaceTypeNotConfiguredException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        protected CookingPlaceTypeNotConfiguredException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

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
