using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>
    /// Non breaking space
    /// </summary>
    public class NoBr : XElement
    {
        public NoBr() 
            : base(TagNobr.Instance.Name)
        {
        }
    }
}
