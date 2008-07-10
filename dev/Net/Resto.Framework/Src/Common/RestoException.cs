using System;
using System.Runtime.Serialization;

namespace Resto.Framework.Common
{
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
    public class RestoRemoteCallException : Exception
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
}
