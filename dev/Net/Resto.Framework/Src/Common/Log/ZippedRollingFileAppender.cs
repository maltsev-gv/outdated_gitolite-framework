using System;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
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
        private readonly Regex fileNameWithoutDateRegex = new Regex(@"(.*)\.(\d{4}-\d{2}-\d{2})", RegexOptions.Compiled);
        private const string DateSuffixPattern = ".yyyy-MM-dd";

        private bool autoCompress;
        private FieldInfo scheduledFileFieldInfo;

        public bool AutoCompress
        {
            get { return autoCompress; }
            set { autoCompress = value; }
        }

        public ZippedRollingFileAppender()
        {
            Init();
        }

        /// <summary>
        /// Конструктор класса
        /// </summary>
        /// <param name="autoCompress">Выполнять ли автоархивацию</param>
        public ZippedRollingFileAppender(bool autoCompress)
        {
            this.autoCompress = autoCompress;
            Init();
        }

        private void Init()
        {
            // устанавливаем параметры appender'a
            // ..тип - по дате 
            RollingStyle = RollingMode.Date;
            // ..формат даты, приписываемой к имени файла "yyyy.MM.dd"
            DatePattern = DateSuffixPattern;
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

        private void ZipLog(string logName)
        {
            Task.Factory.StartNew(
                state =>
                {
                    var fileName = (string)state;
                    // архивируем файл
                    ZipHelper.ZipFile(GetZipFileName(fileName), fileName);
                    // удаляем файл
                    System.IO.File.Delete(fileName);
                },
                logName, TaskCreationOptions.LongRunning
            ).ContinueWith(task => { }, TaskContinuationOptions.OnlyOnFaulted);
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

        /// <summary>
        /// Делает из названия файла вида "*.yyyy-mm-dd", имя вида "yyyy-mm-dd.*" если возможно
        /// </summary>
        private string GetZipFileName(string logName)
        {
            var zipFileName = logName;
            var directory = Path.GetDirectoryName(logName);
            var match = fileNameWithoutDateRegex.Match(Path.GetFileName(logName));
            if (match.Success)
            {
                var fileNamePart = match.Groups[1].Value;
                var datePart = match.Groups[2].Value;
                zipFileName = Path.Combine(directory, datePart + "-" + fileNamePart);
            }
            return zipFileName + ".zip";
        }

    }
}