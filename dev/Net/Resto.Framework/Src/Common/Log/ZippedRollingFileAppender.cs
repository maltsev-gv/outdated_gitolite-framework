using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using JetBrains.Annotations;
using log4net.Core;
using Resto.Framework.Common;

namespace log4net.Appender
{
    /// <summary>
    /// Наследник RollingFileAppender - выполняет сжатие старого лог-файла 
    /// после переключения Appender'a на новый
    /// </summary>
    public sealed class ZippedRollingFileAppender : RollingFileAppender
    {
        private const string ZipFileExtension = ".zip";
        private const string DateSuffixPattern = ".yyyy-MM-dd";

        private readonly Regex fileNameWithoutDateRegex = new Regex(@"(.*)\.(\d{4}-\d{2}-\d{2})", RegexOptions.Compiled);
        private readonly Regex logFilesDateRegex = new Regex(@"(?<year>\d{4})-(?<month>\d{2})-(?<day>\d{2})", RegexOptions.Compiled);
        private readonly Func<RollingFileAppender, string> getScheduledName;

        private bool autoCompress;
        private int logFileAgeDays;

        [UsedImplicitly] // может задаваться через конфиг
        public bool AutoCompress
        {
            get { return autoCompress; }
            set { autoCompress = value; }
        }

        [UsedImplicitly] // может задаваться через конфиг
        public int LogFileAgeDays
        {
            get { return logFileAgeDays; }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException("value", value, "LogFileAgeDays must be nonnegative value");
                logFileAgeDays = value;
            }
        }

        public ZippedRollingFileAppender()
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
            getScheduledName = ExpressionHelper.GetFieldGetter<RollingFileAppender, string>("m_scheduledFilename");
        }

        /// <summary>
        /// Конструктор класса
        /// </summary>
        /// <param name="autoCompress">Выполнять ли автоархивацию</param>
        /// <param name="logFileAgeDays">Сколько дней хранятся старые зазипованные логи</param>
        public ZippedRollingFileAppender(bool autoCompress, int logFileAgeDays)
            : this()
        {
            if (logFileAgeDays < 0)
                throw new ArgumentOutOfRangeException("logFileAgeDays", logFileAgeDays, "logFileAgeDays must be nonnegative value");
            this.autoCompress = autoCompress;
            this.logFileAgeDays = logFileAgeDays;
        }

        /// <summary>
        /// Получить имя файла, куда будет сброшен текущий лог при выполнении условий проверки
        /// </summary>
        private string GetScheduledName()
        {
            return getScheduledName(this);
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
            var logDir = Path.GetDirectoryName(File);
            var curFile = Path.GetFileName(File);
            var logSearchMask = Path.GetFileName(File) + ".*";
            var files = Directory.GetFiles(logDir, logSearchMask);
            // проверяем каждый - не нужно ли его сжать?
            foreach (var file in files)
            {
                // если это текущий лог - сжимать не нужно
                if (StringComparer.InvariantCultureIgnoreCase.Compare(curFile, Path.GetFileName(file)) == 0)
                    continue;
                // если файл уже сжат - сжимать не нужно
                var ext = Path.GetExtension(file);
                if (StringComparer.InvariantCultureIgnoreCase.Compare(ext, ZipFileExtension) == 0)
                    continue;
                // сжимаем файл
                ZipLog(file);
            }
            Task.Factory.StartNew(() => DeleteOldZippedLogs(File, logFileAgeDays), TaskCreationOptions.LongRunning);
        }

        private void DeleteOldZippedLogs(string logFile, int ageDays)
        {
            // крайняя дата, до которой старые логи удаляются
            var utmostDate = DateTime.Today.AddDays(-ageDays);
            // получаем все zip-файлы из текущего каталога лога, имя которых содержит имя лога
            var logDir = Path.GetDirectoryName(logFile);
            var logSearchMask = "*" + Path.GetFileName(logFile) + "*" + ZipFileExtension;
            var files = Directory.GetFiles(logDir, logSearchMask);
            // проверяем дату каждого - не нужно ли удалить?
            foreach (var file in files)
            {
                var match = logFilesDateRegex.Match(file);
                if (!match.Success)
                    return;
                var dayGroup = match.Groups["day"];
                var monthGroup = match.Groups["month"];
                var yearGroup = match.Groups["year"];
                if (dayGroup.Success && monthGroup.Success && yearGroup.Success)
                {
                    var zippedLogDate = new DateTime(int.Parse(yearGroup.Value), int.Parse(monthGroup.Value),
                                            int.Parse(dayGroup.Value));
                    if (zippedLogDate < utmostDate)
                        try
                        {
                            System.IO.File.Delete(file);
                        }
                        catch (IOException)
                        { }
                        catch (UnauthorizedAccessException)
                        { }
                }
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
            ).ContinueWith(task =>
            {
                // ReSharper disable once UnusedVariable
                var ignoredException = task.Exception;
            }, TaskContinuationOptions.OnlyOnFaulted);
        }

        /// <summary>
        /// Перекрытый метод добавления записи в лог
        /// </summary>
        /// <param name="loggingEvent"></param>
        protected override void Append(LoggingEvent loggingEvent)
        {
            // запоминаем текущее имя файла (1), куда будет сброшен текущий лог
            var curScheduledName = GetScheduledName();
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
        private string GetZipFileName([NotNull] string logName)
        {
            if (logName == null)
                throw new ArgumentNullException("logName");

            var zipFileName = logName;
            var match = fileNameWithoutDateRegex.Match(Path.GetFileName(logName));
            if (match.Success)
            {
                var directory = Path.GetDirectoryName(logName);
                var fileNamePart = match.Groups[1].Value;
                var datePart = match.Groups[2].Value;
                zipFileName = Path.Combine(directory, datePart + "-" + fileNamePart);
            }
            return zipFileName + ZipFileExtension;
        }

    }
}