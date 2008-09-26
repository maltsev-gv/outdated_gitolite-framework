using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class Center : XElement
    {
        public Center(object content)
            : base(TagAlign.Center.Name, content)
        {
        }

        public Center(params object[] content)
            : base(TagAlign.Center.Name, content)
        {
        }
    }
}
