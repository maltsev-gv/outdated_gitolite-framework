using System;

namespace Resto.Front.Common.Core
{
    public class MainDispatcherException : Exception
    {
        public MainDispatcherException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}