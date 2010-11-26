using System;
using log4net;

namespace Resto.Framework.Common
{
    public interface ILoggingFactory
    {
        bool Configured { get; }
        void Close();
        // идеальный интерфейс, к которому нужно стремится, включает 3 функции
        void ConfigureFromConfig(string configFileName, string logFilesDirectory);
        void ConfigureFromAppConfig(string logFilesDirectory);
        ILog GetLogger(Type type);
    }
}