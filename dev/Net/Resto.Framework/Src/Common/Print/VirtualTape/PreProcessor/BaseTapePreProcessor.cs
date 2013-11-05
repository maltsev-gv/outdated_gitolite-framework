using System.Text;
using System.Xml;

namespace Resto.CashServer.Agent.Print.VirtualTape
{
    /// <summary>
    /// Базовый класс для препроцессоров 
    /// </summary>
    /// <remarks>Набор свойств класса фактически повторяет свойства <see cref=PrinterDriver/></remarks>
    public abstract class BaseTapePreProcessor : ITapePreProcessor
    {
        /// <summary>
        /// Обработать документ и вернуть понятный для принтера текст 
        /// </summary>
        /// <param name="document">Обрабатываемый документ</param>
        public abstract void Process(XmlNode document);
    }
}
