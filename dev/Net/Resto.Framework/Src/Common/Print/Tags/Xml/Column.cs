using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class Column : XElement
    {
        public Column(params XAttribute[] content)
            : base(TagTable.COLUMN_TAG, content)
        {
        }
    }
}
