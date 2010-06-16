using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>Набор ячеек таблицы. Ячейки задаются слева направо, сверху вниз.</summary>
    public class Cells : XElement
    {
        public Cells() : base(TagTable.CELLS_TAG) { }

        public Cells(params object[] cells) : base(TagTable.CELLS_TAG, cells) { }
    }
}
