using System.Collections.Generic;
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
        /// <summary>
        /// Получить разметку элемента в чеке по умолчанию. Использовать только в плагинах,
        /// потому что для всех встроенных типов разметка должна задаваться в стандартных XSLT.
        /// Разметка должна быть задана с помощью тегов, определённых в <c>Resto.CashServer.Agent.Print.Tags.Xml</c>.
        /// </summary>
        IEnumerable<object> GetDefaultMarkupXml();
    }
}
