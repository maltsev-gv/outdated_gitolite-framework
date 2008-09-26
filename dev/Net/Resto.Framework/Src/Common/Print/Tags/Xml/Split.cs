using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class Split : XElement
    {
        public Split(object content)
            : base(TagFormatter.Split.Name, content)
        {
        }

        public Split(params object[] content)
            : base(TagFormatter.Split.Name, content)
        {
        }
    }
}
