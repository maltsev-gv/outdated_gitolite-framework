using System;
using System.Runtime.Serialization;

namespace Resto.Framework.WcfCommon.ErrorHandling
{
    [DataContract]
    public class ErrorMessage
    {
        public ErrorMessage(Exception error)
        {
            Message = error.Message;
            Exception = error.GetType().Name;
        }
        
        [DataMember(Name = "message")]
        public string Message { get; set; }
        [DataMember(Name = "exception-name")]
        public string Exception { get; set; }
    }
}