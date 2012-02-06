using System;
using System.Runtime.Serialization;

namespace Resto.Framework.Common
{
    [Serializable]
    public sealed class RestoRemoteCallException : Exception
    {
        #region Constructors

        public RestoRemoteCallException() { }

        public RestoRemoteCallException(string message, string originalMessage)
            : base(message)
        {
            this.originalMessage = originalMessage;
        }


        public RestoRemoteCallException(string message, Exception innerException, string originalMessage)
            : base(message, innerException)
        {
            this.originalMessage = originalMessage;
        }

        protected RestoRemoteCallException(SerializationInfo info, StreamingContext context)
            : base(info, context) { }

        #endregion

        #region Properties

        public string OriginalMessage
        {
            get { return originalMessage; }
        }

        public bool IsWarning { get; set; }

        #endregion

        #region Data Members

        private readonly string originalMessage;

        #endregion
    }
}