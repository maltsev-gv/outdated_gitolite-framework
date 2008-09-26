using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>
    /// Font 2
    /// </summary>
    public class F2 : XElement
    {
        public F2(object content)
            : base(TagFont.F2.Name, content)
        {
        }

        public F2(params object[] content)
            : base(TagFont.F2.Name, content)
        {
        }
    }
}
