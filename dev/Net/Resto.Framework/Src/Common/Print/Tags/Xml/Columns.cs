using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class Columns : XElement
    {
        public Columns(params Column[] content)
            : base(TagTable.COLUMNS_TAG, content)
        {
        }
    }
}
