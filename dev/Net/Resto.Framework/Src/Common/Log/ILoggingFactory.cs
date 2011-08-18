using System;
using JetBrains.Annotations;
using log4net;

namespace Resto.Framework.Common
{
    public interface ILoggingFactory
    {
        bool Configured { get; }
        // идеальный интерфейс, к которому нужно стремится, включает 3 функции
        void ConfigureFromConfig(string configFileName, string logFilesDirectory);
        void ConfigureFromAppConfig(string logFilesDirectory);
        [NotNull]
        ILog GetLogger(Type type);
        [NotNull]
        ILog GetLogger<T>();
    }
}