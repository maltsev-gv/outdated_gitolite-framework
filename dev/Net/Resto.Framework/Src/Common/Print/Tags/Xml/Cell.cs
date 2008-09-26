using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class Cell : XElement
    {
        public Cell(object content)
            : base(TagTable.CELL_TAG, content)
        {
        }

        public Cell(params object[] content)
            : base(TagTable.CELL_TAG, content)
        {
        }
    }
}
