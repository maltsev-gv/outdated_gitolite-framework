using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>Набор ячеек таблицы. Ячейки задаются слева направо, сверху вниз.</summary>
    public sealed class Cells : XElement
    {
        public Cells() : base(TagTable.CELLS_TAG) { }

        public Cells(params Cell[] cells) : base(TagTable.CELLS_TAG, cells) { }

        /// TODO избавиться или поставить проверку типа
        public Cells(params object[] cells) : base(TagTable.CELLS_TAG, cells) { }
    }
}