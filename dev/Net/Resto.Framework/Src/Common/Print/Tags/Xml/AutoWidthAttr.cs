using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>Вычислять ли ширину столбца таблицы автоматически по его содержимому.</summary>
    public class AutoWidthAttr : XAttribute
    {
        public AutoWidthAttr() : base(TagTable.AUTOWIDTH_ATTR, "") { }
    }
}
