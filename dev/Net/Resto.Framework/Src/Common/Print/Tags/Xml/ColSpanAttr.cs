using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class ColSpanAttr : XAttribute
    {
        public ColSpanAttr(string value)
            : base(TagTable.COLSPAN_ATTRIBUTE, value)
        {
        }
    }
}
