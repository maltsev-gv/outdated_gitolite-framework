using System;
using log4net;
using log4net.Appender;
using log4net.Config;
using log4net.Layout;

namespace Resto.Framework.Common
{
    public class LogFactory
    {
        private static ConsoleAppender consoleAppender;
        private static FileAppender fileAppender;

        public const string DEFAULT_LOG_PATTERN = @"[%d] %5p [%t] (%M@%F:%L) - %m%n";
        public const string SHORT_LOG_PATTERN = @"[%date{HH:mm:ss,fff}] %5p [%t] [%type{1}:%M] - %m%n";

        public static void Close()
        {
            if (consoleAppender != null)
                consoleAppender.Close();
            if (fileAppender != null)
                fileAppender.Close();
            LogManager.ShutdownRepository();
        }

        public static void Reconfigure(string logFileName)
        {
            Reconfigure(logFileName, DEFAULT_LOG_PATTERN);
        }

        public static void Reconfigure(string logFileName, string logPattern)
        {
            Reconfigure(logFileName, logPattern, new FileAppender.ExclusiveLock());
        }

        public static void Reconfigure(string logFileName, string logPattern, FileAppender.LockingModelBase lockingModel)
        {
            Close();
            PatternLayout layout = new PatternLayout(logPattern);
            consoleAppender = new ConsoleAppender();
            consoleAppender.Layout = layout;
            fileAppender = new FileAppender();
            fileAppender.File = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + @"\Resto\" + logFileName;
            fileAppender.Layout = layout;
            if (lockingModel != null)
                fileAppender.LockingModel = lockingModel;
            BasicConfigurator.Configure(consoleAppender);
            BasicConfigurator.Configure(fileAppender);
            fileAppender.ActivateOptions();
            consoleAppender.ActivateOptions();          
        }

        static LogFactory()
        {
            Reconfigure("back-log.log");
        }

        public static ILog GetLogger(Type type)
        {
            return LogManager.GetLogger(type);
        }
    }

}