using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>
    /// xml-элемент Штрих-код
    /// </summary>
    public class BarCode : XElement
    {
        public BarCode(string content)
            : base(TagBarCode.Instance.Name, content)
        {
        }
    }
}
