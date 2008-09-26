using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class Right : XElement
    {
        public Right(object content)
            : base(TagAlign.Right.Name, content)
        {
        }

        public Right(params object[] content)
            : base(TagAlign.Right.Name, content)
        {
        }
    }
}
