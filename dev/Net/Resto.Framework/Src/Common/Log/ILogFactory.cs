using System;
using log4net;

namespace Resto.Framework.Common
{
    public interface ILogFactory
    {
        bool Configured { get; }
        void Close();
        void ConfigureFromConfig(string configFileName, string logFilesDirectory);
        void ConfigureFromConfig(string configFileName, string logFilesDirectory, string mainLogFileName);
        void ConfigureFromAppConfig(string logFilesDirectory);
        ILog GetLogger(Type type);
    }
}
