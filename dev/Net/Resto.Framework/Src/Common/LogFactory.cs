using System;
using log4net;
using log4net.Appender;
using log4net.Config;
using log4net.Core;
using log4net.Layout;

namespace Resto.Framework.Common
{
    public class LogFactory
    {
        private static bool configured;

        private static ConsoleAppender consoleAppender;
        private static FileAppender fileAppender;

        public const string DEFAULT_LOG_PATTERN = @"[%d] %5p [%t] (%M@%F:%L) - %m%n";
        public const string SHORT_LOG_PATTERN = @"[%date{HH:mm:ss,fff}] %5p [%t] [%type{1}:%M] - %m%n";

        public const string DEFAULT_LOG_THRESHOLD = "DEBUG";

        public static void Close()
        {
            if (consoleAppender != null)
                consoleAppender.Close();
            if (fileAppender != null)
                fileAppender.Close();
            LogManager.ShutdownRepository();
            configured = false;
        }

        public static void Configure(string logFileName)
        {
            Configure(logFileName, DEFAULT_LOG_PATTERN);
        }

        public static void Configure(string logFileName, string logPattern)
        {
            Configure(logFileName, logPattern, new FileAppender.ExclusiveLock());
        }

        public static void Configure(string logFileName, string logPattern, FileAppender.LockingModelBase lockingModel)
        {
            Close();
            PatternLayout layout = new PatternLayout(logPattern);
            consoleAppender = new ConsoleAppender();
            consoleAppender.Layout = layout;
            fileAppender = new FileAppender();
            fileAppender.File = logFileName;
            fileAppender.Layout = layout;
            if (lockingModel != null)
                fileAppender.LockingModel = lockingModel;
            BasicConfigurator.Configure(consoleAppender);
            BasicConfigurator.Configure(fileAppender);
            fileAppender.ActivateOptions();
            consoleAppender.ActivateOptions();
            configured = true;
        }

        /// <summary>
        /// Учтановить уровень логгирования для текущего AppDomain
        /// </summary>
        /// <param name="logThreshold">Уровень логгирования (регистронечувствительно). Возможные значения  - 
        /// 'ALL', 'DEBUG', 'INFO', 'WARNING', 'ERROR', 'FATAL', 'OFF'</param>
        public static void SetLogThreshold(string logThreshold)
        {
            switch (logThreshold.Trim().ToUpper())
            {
                case "ALL":
                    LogManager.GetRepository().Threshold = Level.All;
                    break;
                case "INFO":
                    LogManager.GetRepository().Threshold = Level.Info;
                    break;
                case "ERROR":
                    LogManager.GetRepository().Threshold = Level.Error;
                    break;
                case "FATAL":
                    LogManager.GetRepository().Threshold = Level.Fatal;
                    break;
                case "DEBUG":
                    LogManager.GetRepository().Threshold = Level.Debug;
                    break;
                case "WARNING":
                    LogManager.GetRepository().Threshold = Level.Warn;
                    break;
                case "OFF":
                    LogManager.GetRepository().Threshold = Level.Off;
                    break;
            }
        }
        
        public static void InitForBack()
        {
            Configure(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + @"\Resto\" +
                        "back-log.log");
        }

        public static ILog GetLogger(Type type)
        {
            if (!configured)
                throw new RestoException("Log factory not configured. Use LogFactory.Configure() method first");
            return LogManager.GetLogger(type);
        }
    }

}