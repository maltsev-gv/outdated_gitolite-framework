
using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class FormatterAttr : XAttribute
    {
        public FormatterAttr(string value)
            : base(TagTable.FORMATTER_ATTRIBUTE, value)
        {
        }
    }
}
