using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class Pair : XElement
    {
        public Pair(string leftContent, string rightContent) : this(leftContent, rightContent, false) { }

        public Pair(string leftContent, string rightContent, bool fitLeft)
            : base("pair",
            new XAttribute("left", leftContent),
            new XAttribute("right", rightContent),
            new XAttribute("fit", fitLeft ? "left" : "right")) { }
    }
}
