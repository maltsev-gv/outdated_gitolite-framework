namespace Resto.Framework.Common
{
    /// <summary>
    /// Интерфейс для вывода GUI-сообщений.
    /// </summary>
    public interface IMessageShower
    {
        /// <summary>
        /// Выводит диалог подтверждения с данным текстом.
        /// </summary>
        /// <param name="message">Текст соообщения для подтверждения.</param>
        /// <returns>
        /// Значение, указывающее, было ли дано подтверждение.
        /// </returns>
        bool IsConfirmed(string message);
    }
}
