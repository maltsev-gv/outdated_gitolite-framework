using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class WidthAttr : XAttribute
    {
        public WidthAttr(string value)
            : base(TagTable.WIDTH_ATTRIBUTE, value)
        {
        }
    }
}
