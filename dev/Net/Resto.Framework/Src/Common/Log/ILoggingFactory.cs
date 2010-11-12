using System;
using log4net;

namespace Resto.Framework.Common
{
    public interface ILoggingFactory
    {
        bool Configured { get; }
        void Close();
        void ConfigureFromAppConfig(string logFilesDirectory);
        ILog GetLogger(Type type);
    }
}