using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class Wrap : XElement
    {
        public Wrap(object content)
            : base(TagFormatter.Wrap.Name, content)
        {
        }

        public Wrap(params object[] content)
            : base(TagFormatter.Wrap.Name, content)
        {
        }
    }
}
