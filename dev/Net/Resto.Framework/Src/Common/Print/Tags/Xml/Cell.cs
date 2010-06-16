using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>Ячейка таблицы.</summary>
    public class Cell : XElement
    {
        protected Cell(string name, params object[] content) : base(name, content) { }

        public Cell(object content) : base(TagTable.CELL_TAG, content) { }

        public Cell(params object[] content) : base(TagTable.CELL_TAG, content) { }
    }
}
