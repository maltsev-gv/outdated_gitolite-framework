using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>Столбцы таблицы.</summary>
    public sealed class Columns : XElement
    {
        public Columns(params ColumnBase[] content) : base(TagTable.COLUMNS_TAG, content) { }
    }
}
