using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class BellAttr : XAttribute
    {
        public BellAttr()
            : base(TagUtil.Bell.Name, "")
        {
        }
    }
}
