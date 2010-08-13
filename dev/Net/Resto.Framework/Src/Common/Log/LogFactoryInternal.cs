using System;
using log4net;
using log4net.Config;

namespace Resto.Framework.Common
{
    internal sealed class LogFactoryInternal : ILogFactory
    {
        /// <summary>
        /// Признак инициализированности класса
        /// </summary>
        private bool configured;
        public bool Configured
        {
            get { return configured; }
        }

        /// <summary>
        /// Зыкрыть все используемые логгеры, освободить рессурсы
        /// </summary>
        public void Close()
        {
            if (!configured)
                return;
            LogManager.ShutdownRepository();
            configured = false;
        }

        public void ConfigureFromConfig(string configFileName, string logFilesDirectory, string mainLogFileName)
        {
            ThreadContext.Properties["LogFilesDir"] = logFilesDirectory;
            ThreadContext.Properties["MainLogFileName"] = mainLogFileName;
            XmlConfigurator.Configure(new Uri(configFileName));
            configured = true;
        }

        public void ConfigureFromConfig(string configFileName, string logFilesDirectory)
        {
            ThreadContext.Properties["LogFilesDir"] = logFilesDirectory;
            XmlConfigurator.Configure(new Uri(configFileName));
            configured = true;
        }

        public void ConfigureFromAppConfig(string logFilesDirectory)
        {
            ThreadContext.Properties["LogFilesDir"] = logFilesDirectory;
            XmlConfigurator.Configure();
            configured = true;
        }

        /// <summary>
        /// Получить экземпляр логгера
        /// </summary>
        /// <param name="type">Тип, который будет ассоциирован с логгером</param>
        /// <returns>интерфейс ILog для использования</returns>
        ILog ILogFactory.GetLogger(Type type)
        {
            if (!configured)
                throw new RestoException("Log factory not configured. Use LogFactory.Instance.Configure() method first");
            return LogManager.GetLogger(type);
        }
    }
}
