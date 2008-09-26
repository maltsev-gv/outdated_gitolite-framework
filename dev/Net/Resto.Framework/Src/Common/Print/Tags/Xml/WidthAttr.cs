using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class WidthAttr : XAttribute
    {
        public WidthAttr(string value)
            : base("width", value)
        {
        }
    }
}
