using System;
using System.Reflection;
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
            m_originalMessage = originalMessage;
        }


        public RestoRemoteCallException(string message, Exception innerException, string originalMessage)
            : base(message, innerException)
        {
            m_originalMessage = originalMessage;
        }

        protected RestoRemoteCallException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        #endregion

        #region Properties

        public string OriginalMessage
        {
            get { return m_originalMessage; }
        }

        public bool IsWarning{get; set;}

        #endregion

        #region Data Members

        private string m_originalMessage;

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


    public static class ExceptionHelper
    {
        /// <summary>
        /// Получить исключение типа <typeparamref name="T"/> из обычного исключения путем приведения или извлечения из InnerException. 
        /// Может быть полезно для извлечения исключений из различных заверток, вроде TargetInvocationException. 
        /// </summary>
        /// <param name="ex">Корневое исключение</param>
        /// <returns>Исключение известного типа извлеченное из InnerException (или приведенное корневое) 
        /// / null - если не удалось найти исключение</returns>
        public static T GetException<T>(this Exception ex) where T : Exception
        {
            if (ex == null)
            {
                return null;
            } 
            if (ex is T)
            {
                return (T)ex;
            }
            return GetException<T>(ex.InnerException);
        }

        private static readonly MethodInfo prepForRemoting =
            typeof(Exception).GetMethod("PrepForRemoting", BindingFlags.NonPublic | BindingFlags.Instance);

        public static Exception PrepareForRethrow(this Exception exception)
        {
            if (exception == null)
            {
                throw new ArgumentNullException("exception");
            }
            prepForRemoting.Invoke(exception, new object[0]);
            return exception;
        }
    }
}
