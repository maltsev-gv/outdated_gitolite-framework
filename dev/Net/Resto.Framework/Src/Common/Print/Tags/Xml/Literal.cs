using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>
    /// Print text as is, without formatting
    /// </summary>
    public class Literal : XElement
    {
        public Literal(string content)
            : base(TagLiteral.Instance.Name, content)
        {
        }
    }
}
