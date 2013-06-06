using System.Xml.Linq;

namespace Resto.Framework.Common.Print.CustomMarkup
{
    public interface IChequeMarkupItem
    {
        /// <summary>
        /// Получить данные для формирования чека. Возвращённый элемент должен иметь уникальное
        /// для системы имя и содержать все данные, необходимые для формирования разметки чека.
        /// </summary>
        XElement GetDataXml();
    }
}