using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>Столбец таблицы.</summary>
    public sealed class Column : XElement
    {
        public Column(params XAttribute[] content) : base(TagTable.COLUMN_TAG, content) { }
    }
}