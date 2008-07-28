using System;
using System.IO;
using System.Reflection;
using log4net.Core;
using Resto.Framework.Common;

namespace log4net.Appender
{
    /// <summary>
    /// Наследник RollingFileAppender - выполняет сжатие старого лог-файла 
    /// после переключения Appender'a на новый
    /// </summary>
    public class ZippedRollingFileAppender : RollingFileAppender
    {
        private const string DATE_PATTERN = ".dd.MM.yyy";
        //private const int MAX_LOG_SIZE = 1024*1024*10;

        private bool autoCompress;
        private FieldInfo scheduledFileFieldInfo;

        public bool AutoCompress
        {
            get { return autoCompress; }
            set { autoCompress = value; }
        }

        public ZippedRollingFileAppender()
        {
            init();
        }

        /// <summary>
        /// Конструктор класса
        /// </summary>
        /// <param name="autoCompress">Выполнять ли автоархивацию</param>
        public ZippedRollingFileAppender(bool autoCompress)
        {
            this.autoCompress = autoCompress;
            init();
        }

        private void init()
        {
            // устанавливаем параметры appender'a
            // ..тип - по дате 
            RollingStyle = RollingMode.Date;
            // ..формат даты, приписываемой к имени файла "dd.MM.yyyy"
            DatePattern = DATE_PATTERN;
            // .. максимально допустимый размер после которого будет выполнено переключение
            //MaxFileSize = MAX_LOG_SIZE;
            // запоминаем FieldInfo private поля базового класса.
            // Оно будет использоваться для определения факта переключения на новый лог-файл
            scheduledFileFieldInfo = GetType().BaseType.GetField(
                "m_scheduledFilename", 
                BindingFlags.NonPublic | BindingFlags.Instance);
        }

        /// <summary>
        /// Получить имя файла, куда будет сброшен текущий лог при выполнении условий проверки
        /// </summary>
        /// <returns></returns>
        private string GetScheduledName()
        {
            return (string)scheduledFileFieldInfo.GetValue(this);   
        }

        /// <summary>
        /// Перекрытый метод инициализации
        /// </summary>
        public override void ActivateOptions()
        {
            //вызываем базовый метод - он может выполнить переключение LOG-файла
            base.ActivateOptions();
            // если автосжатие не используется - ничего не делаем
            if (!autoCompress)
                return;

            // получаем все файлы из текущего каталога лога, имя которых подобно имени лога
            string logDir = Path.GetDirectoryName(File);
            string curFile = Path.GetFileName(File);
            string logSearchMask = Path.GetFileName(File) + ".*";
            string[] files = Directory.GetFiles(logDir, logSearchMask);
            // проверяем каждый - не нужно ли его сжать?
            foreach (string file in files)
            {
                // если это текущий лог - сжимать не нужно
                if (String.Compare(curFile, Path.GetFileName(file), true) == 0)
                    continue;
                // если файл уже сжат - сжимать не нужно
                string ext = Path.GetExtension(file);
                if (ext.ToUpper() == ".ZIP")
                    continue;
                // сжимаем файл
                ZipLog(file);
            }
        }

        private static void ZipLog(string logName)
        {
            try
            {
                // архивируем файл
                ZipHelper.ZipFile(logName + ".zip", logName);
                // удаляем файл
                System.IO.File.Delete(logName);
            }
            catch
            {
            }            
        }
        /// <summary>
        /// Перекрытый метод добавления записи в лог
        /// </summary>
        /// <param name="loggingEvent"></param>
        protected override void Append(LoggingEvent loggingEvent)
        {
            // запоминаем текущее имя файла (1), куда будет сброшен текущий лог
            string curScheduledName = GetScheduledName();
            // выполняем метод родительского класса
            base.Append(loggingEvent);
            // если нужно - проверяем, был ли выполнен сброс текущего лога
            // Признак - изменилось имя файла (1)
            if ((autoCompress) && (GetScheduledName() != curScheduledName))
            {
                ZipLog(curScheduledName);
            }
        }
    }
}