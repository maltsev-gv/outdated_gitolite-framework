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

        #endregion

        #region Properties

        public string OriginalMessage
        {
            get { return m_originalMessage; }
        }

        #endregion

        #region Data Members

        private string m_originalMessage;

        #endregion
    }
}
