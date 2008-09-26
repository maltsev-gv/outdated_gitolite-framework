using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class Left : XElement
    {
        public Left(object content)
            : base(TagAlign.Left.Name, content)
        {
        }

        public Left(params object[] content)
            : base(TagAlign.Left.Name, content)
        {
        }
    }
}
