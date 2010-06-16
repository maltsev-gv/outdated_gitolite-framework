using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>Столбцы таблицы.</summary>
    public class Columns : XElement
    {
        public Columns(params Column[] content) : base(TagTable.COLUMNS_TAG, content) { }
    }
}
