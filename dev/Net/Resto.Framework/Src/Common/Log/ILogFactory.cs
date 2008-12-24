using System;
using log4net;
using log4net.Appender;

namespace Resto.Framework.Common
{
    public interface ILogFactory
    {
        bool Configured { get; }
        void Close();
        void Configure(string logFileName);
        void Configure(string logFileName, string logPattern);
        void Configure(string logFileName, string logPattern, FileAppender.LockingModelBase lockingModel);
        void Configure(string logFileName, string logPattern,
                       FileAppender.LockingModelBase lockingModel, bool useAutoSplit, bool useAutoCompress);
        void ConfigureFromAppConfig(string logFilesDirectory);
        void SetLogThreshold(string logThreshold);
        void InitForBack();
        ILog GetLogger(Type type);
    }
}
