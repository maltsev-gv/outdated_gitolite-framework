using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public abstract class ColumnBase : XElement
    {
        protected ColumnBase(XName name, params XAttribute[] attributes)
            : base(name, attributes)
        { }
    }
}
