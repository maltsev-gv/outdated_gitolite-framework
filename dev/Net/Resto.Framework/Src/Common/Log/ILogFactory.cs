using log4net.Appender;

namespace Resto.Framework.Common
{
    //[Obsolete("Конфигурация должна быть задана в .config-файле. Следует использовать интерфейс ILoggingFactory")]
    public interface ILogFactory : ILoggingFactory
    {
        void Configure(string logFileName);
        void Configure(string logFileName, string logPattern);
        void Configure(string logFileName, string logPattern, FileAppender.LockingModelBase lockingModel);
        void Configure(string logFileName, string logPattern, FileAppender.LockingModelBase lockingModel, bool useAutoSplit, bool useAutoCompress);
        void Configure(string logFileName, string logPattern, FileAppender.LockingModelBase lockingModel, bool useAutoSplit, bool useAutoCompress, int maxKeepingLogs);
        void SetLogThreshold(string logThreshold);
        void InitForBack();
    }
}
