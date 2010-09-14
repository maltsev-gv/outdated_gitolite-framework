namespace Resto.Framework.Common
{
    /// <summary>
    /// Класс-фабрика для получения экземпляров логгера
    /// </summary>
    public class LogFactory
    {
        public static ILogFactory Instance
        {
            get { return UnityHelper.GetFactoryContainer().Resolve<ILogFactory>(); }
        }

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
        /// Маска форматирования лога с выравниванием по столбцам.
        /// </summary>
        public const string ALLIGNED_LOG_PATTERN = @"[%date{yyyy-MM-dd HH:mm:ss,fff}] %5p [%3.3t] [%20.20type{1}:%-24.24M] - %m%n";

        /// <summary>
        /// Уровень лога по умолчанию (DEBUG)
        /// </summary>
        public const string DEFAULT_LOG_THRESHOLD = "DEBUG";

        /// <summary>
        /// Маска форматирования дат для вывода в лог
        /// </summary>
        public const string DEFAULT_DATE_TIME_FORMAT = "dd:MM:yyyy HH:mm:ss";
    }
}