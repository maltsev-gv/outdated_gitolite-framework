using System;
using log4net;
using log4net.Appender;
using log4net.Config;
using log4net.Layout;

namespace Resto.Framework.Common
{
    public class LogFactory
    {
        static LogFactory()
        {
            PatternLayout layout = new PatternLayout(@"[%d] %5p [%t] (%M@%F:%L) - %m%n");
            ConsoleAppender consoleAppender = new ConsoleAppender();
            consoleAppender.Layout = layout;
            FileAppender appender = new FileAppender();
            appender.File = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + @"\Resto\back-log.log";
            appender.Layout = layout;
            BasicConfigurator.Configure(consoleAppender);
            BasicConfigurator.Configure(appender);
            appender.ActivateOptions();
            consoleAppender.ActivateOptions();
        }

        public static ILog GetLogger(Type type)
        {
            return LogManager.GetLogger(type);
        }
    }

}