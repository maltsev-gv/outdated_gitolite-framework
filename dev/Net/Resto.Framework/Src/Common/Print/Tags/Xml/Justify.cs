using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class Justify : XElement
    {
         public Justify(object content)
            : base(TagAlign.Justify.Name, content)
        {
        }

        public Justify(params object[] content)
            : base(TagAlign.Justify.Name, content)
        {
        }
    }
}
