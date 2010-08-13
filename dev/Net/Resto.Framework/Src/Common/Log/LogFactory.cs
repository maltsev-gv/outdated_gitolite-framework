namespace Resto.Framework.Common
{
    /// <summary>
    /// Класс-фабрика для получения экземпляров логгера
    /// </summary>
    public sealed class LogFactory
    {
        public static ILogFactory Instance
        {
            get { return UnityHelper.GetFactoryContainer().Resolve<ILogFactory>(); }
        }

        /// <summary>
        /// Короткая маска форматирования лога
        /// [HH.mm.ss] уровень лога [ID нити] [название типа:название метода]
        /// </summary>
        public const string SHORT_LOG_PATTERN = @"[%date{HH:mm:ss,fff}] %5p [%t] [%type{1}:%M] - %m%n";
    }
}