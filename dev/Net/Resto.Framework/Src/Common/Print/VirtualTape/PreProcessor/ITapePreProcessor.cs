using System.Xml;

namespace Resto.CashServer.Agent.Print.VirtualTape
{
    /// <summary>
    /// Базовый интерфейс для всех преобработчиков ленты печати.
    /// </summary>
    /// <remarks>Данный интерфейс введен для того чтобы иметь возможность проводить \
    /// дополнительную обработку ленты ITape</remarks>
    /// <see cref="DefaultTapePreProcessor"/>
    /// <see cref="FileTapePreProcessor"/>
    public interface ITapePreProcessor
    {
        /// <summary>
        /// Обработать документ и вернуть понятный для принтера текст 
        /// </summary>
        /// <param name="document">Обрабатываемый документ</param>
        void Process(XmlNode document);
    }
}
