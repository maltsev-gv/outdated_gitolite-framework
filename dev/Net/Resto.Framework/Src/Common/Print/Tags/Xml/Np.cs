using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>
    /// NEw paragraph
    /// </summary>
    public class Np : XElement
    {
        public Np() 
            : base(TagNp.Instance.Name)
        {
        }
    }
}
