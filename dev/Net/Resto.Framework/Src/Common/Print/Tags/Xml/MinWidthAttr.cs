using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>Минимальная ширина столбца таблицы, если задан атрибут <see cref="AutoWidthAttr"/>.</summary>
    public class MinWidthAttr : XAttribute
    {
        public MinWidthAttr(int value) : base(TagTable.MINWIDTH_ATTR, value) { }
    }
}
