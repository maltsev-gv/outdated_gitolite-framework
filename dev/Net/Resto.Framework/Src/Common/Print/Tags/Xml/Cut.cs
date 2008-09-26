using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class Cut : XElement
    {
        public Cut(object content)
            : base(TagFormatter.Cut.Name, content)
        {
        }

        public Cut(params object[] content)
            : base(TagFormatter.Cut.Name, content)
        {
        }
    }
}
