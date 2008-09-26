using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>
    /// New line
    /// </summary>
    public class Br : XElement
    {
        public Br() 
            : base(TagBr.Instance.Name)
        {
        }
    }
}
