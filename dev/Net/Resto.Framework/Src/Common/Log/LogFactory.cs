using System;
using log4net;
using log4net.Appender;
using log4net.Config;
using log4net.Core;
using log4net.Layout;

namespace Resto.Framework.Common
{
    public interface ILogFactory
    {
        bool Configured { get; }

        /// <summary>
        /// Зыкрыть все используемые логгеры, освободить рессурсы
        /// </summary>
        void Close();

        /// <summary>
        /// Задать конфигурационные параметры
        /// </summary>
        /// <param name="logFileName">Полный путь к лог-файлу</param>
        void Configure(string logFileName);

        /// <summary>
        /// Задать конфигурационные параметры
        /// </summary>
        /// <param name="logFileName">Полный путь к лог-файлу</param>
        /// <param name="logPattern">Шаблон форматирования лога</param>
        void Configure(string logFileName, string logPattern);

        /// <summary>
        /// Задать конфигурационные параметры
        /// </summary>
        /// <param name="logFileName">Полный путь к лог-файлу</param>
        /// <param name="logPattern">Шаблон форматирования лога</param>
        /// <param name="lockingModel">Модель блокировки лог-файла</param>
        void Configure(string logFileName, string logPattern, 
                                       FileAppender.LockingModelBase lockingModel);

        /// <summary>
        /// Задать конфигурационные параметры
        /// </summary>
        /// <param name="logFileName">Полный путь к лог-файлу</param>
        /// <param name="logPattern">Шаблон форматирования лога</param>
        /// <param name="lockingModel">Модель блокировки лог-файла</param>
        /// <param name="useAutoSplit">Использовать ли авторазбиение лога</param>
        /// <param name="useAutoCompress">Использовать ли автосжатие лога</param>
        void Configure(string logFileName, string logPattern, 
                                       FileAppender.LockingModelBase lockingModel, bool useAutoSplit, bool useAutoCompress);

        void ConfigureFromAppConfig(string logFilesDirectory);

        /// <summary>
        /// Учтановить уровень логгирования для текущего AppDomain
        /// </summary>
        /// <param name="logThreshold">Уровень логгирования (регистронечувствительно). Возможные значения  - 
        /// 'ALL', 'DEBUG', 'INFO', 'WARNING', 'ERROR', 'FATAL', 'OFF'</param>
        void SetLogThreshold(string logThreshold);

        /// <summary>
        /// Инициализировать фабрику "по старой схеме" для BackOffice
        /// </summary>
        void InitForBack();

        /// <summary>
        /// Получить экземпляр логгера
        /// </summary>
        /// <param name="type">Тип, который будет ассоциирован с логгером</param>
        /// <returns>интерфейс ILog для использования</returns>
        ILog GetLogger(Type type);
    }

    public static class LogFactory
    {
        /// <summary>
        /// Безопасная инициализация синглтона. Либо надо перевести на Unity
        /// </summary>
        private static readonly ILogFactory instance = new LogFactoryInternal();
        public static ILogFactory Instance
        {
            get
            {
                return instance;
            }
        }
    }

    /// <summary>
    /// Класс-фабрика для получения экземпляров логгера
    /// </summary>
    public class LogFactoryInternal : ILogFactory
    {
        // признак инициализированности класса
        private bool configured;
        public bool Configured
        {
            get { return configured; }
        }
        // аppender для консоли
        private ConsoleAppender consoleAppender;
        // appender для файла
        private FileAppender fileAppender;
        
        /// <summary>
        /// Полная маска форматирования лога
        /// [Дата/время] уровень лога [ID нити] (Метод@Модуль:Строка)
        /// </summary>
        public const string DEFAULT_LOG_PATTERN = @"[%d] %5p [%t] (%M@%F:%L) - %m%n";
        
        /// <summary>
        /// Короткая маска форматирования лога
        /// [HH.mm.ss] уровень лога [ID нити] [название типа:название метода]
        /// </summary>
        public const string SHORT_LOG_PATTERN = @"[%date{HH:mm:ss,fff}] %5p [%t] [%type{1}:%M] - %m%n";
        //public const string SHORT_LOG_PATTERN = @"[%date{HH:mm:ss,fff}] %5p [%t] - %m%n";


        /// <summary>
        /// Уровень лога по умолчанию (DEBUG)
        /// </summary>
        public const string DEFAULT_LOG_THRESHOLD = "DEBUG";

        /// <summary>
        /// Маска форматирования дат для вывода в лог
        /// </summary>
        public const string DEFAULT_DATE_TIME_FORMAT = "dd:MM:yyyy HH:mm:ss";

        /// <summary>
        /// Зыкрыть все используемые логгеры, освободить рессурсы
        /// </summary>
        public void Close()
        {
            if (!configured)
                return;
            if (consoleAppender != null)
                consoleAppender.Close();
            if (fileAppender != null)
                fileAppender.Close();
            LogManager.ShutdownRepository();
            configured = false;
        }

        /// <summary>
        /// Задать конфигурационные параметры
        /// </summary>
        /// <param name="logFileName">Полный путь к лог-файлу</param>
        public void Configure(string logFileName)
        {
            Configure(logFileName, DEFAULT_LOG_PATTERN);
        }

        /// <summary>
        /// Задать конфигурационные параметры
        /// </summary>
        /// <param name="logFileName">Полный путь к лог-файлу</param>
        /// <param name="logPattern">Шаблон форматирования лога</param>
        public void Configure(string logFileName, string logPattern)
        {
            Configure(logFileName, logPattern, new FileAppender.ExclusiveLock());
        }

        /// <summary>
        /// Задать конфигурационные параметры
        /// </summary>
        /// <param name="logFileName">Полный путь к лог-файлу</param>
        /// <param name="logPattern">Шаблон форматирования лога</param>
        /// <param name="lockingModel">Модель блокировки лог-файла</param>
        public void Configure(string logFileName, string logPattern, 
            FileAppender.LockingModelBase lockingModel)
        {
            Configure(logFileName, logPattern, lockingModel, false, false);
        }

        /// <summary>
        /// Задать конфигурационные параметры
        /// </summary>
        /// <param name="logFileName">Полный путь к лог-файлу</param>
        /// <param name="logPattern">Шаблон форматирования лога</param>
        /// <param name="lockingModel">Модель блокировки лог-файла</param>
        /// <param name="useAutoSplit">Использовать ли авторазбиение лога</param>
        /// <param name="useAutoCompress">Использовать ли автосжатие лога</param>
        public void Configure(string logFileName, string logPattern, 
            FileAppender.LockingModelBase lockingModel, bool useAutoSplit, bool useAutoCompress)
        {
            Close();
            PatternLayout layout = new PatternLayout(logPattern);
            consoleAppender = new ConsoleAppender();
            consoleAppender.Layout = layout;

            if (!useAutoSplit)
            {
                fileAppender = new FileAppender();
            }
            else
            {
                fileAppender = new ZippedRollingFileAppender(useAutoCompress);
            }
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

        public void ConfigureFromAppConfig(string logFilesDirectory)
        {
            ThreadContext.Properties["LogFileDir"] = logFilesDirectory;
            XmlConfigurator.Configure();
            configured = true;
        }

        /// <summary>
        /// Учтановить уровень логгирования для текущего AppDomain
        /// </summary>
        /// <param name="logThreshold">Уровень логгирования (регистронечувствительно). Возможные значения  - 
        /// 'ALL', 'DEBUG', 'INFO', 'WARNING', 'ERROR', 'FATAL', 'OFF'</param>
        public void SetLogThreshold(string logThreshold)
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
        
        /// <summary>
        /// Инициализировать фабрику "по старой схеме" для BackOffice
        /// </summary>
        public void InitForBack()
        {
            Configure(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)
                    + @"\iiko\" + "back-log.log", SHORT_LOG_PATTERN);
        }

        /// <summary>
        /// Получить экземпляр логгера
        /// </summary>
        /// <param name="type">Тип, который будет ассоциирован с логгером</param>
        /// <returns>интерфейс ILog для использования</returns>
        public ILog GetLogger(Type type)
        {
            if (!configured)
                throw new RestoException("Log factory not configured. Use LogFactory.Instance.Configure() method first");
            return LogManager.GetLogger(type);
        }
    }

}