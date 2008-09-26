using System.Collections.Generic;
using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class Cells : XElement
    {
        public Cells()
            : base(TagTable.CELLS_TAG)
        {
        }

        public Cells(params object[] cells)
            : base(TagTable.CELLS_TAG, cells)
        {
        }

        public Cells(IEnumerable<Cell> cells)
            : base(TagTable.CELLS_TAG, cells)
        {
        }
    }
}
