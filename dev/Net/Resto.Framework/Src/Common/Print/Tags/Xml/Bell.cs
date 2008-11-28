using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>
    /// Кухонный звонок
    /// </summary>
    public class Bell : XElement
    {
        public Bell()
            : base("bell")
        {
        }
    }
}
