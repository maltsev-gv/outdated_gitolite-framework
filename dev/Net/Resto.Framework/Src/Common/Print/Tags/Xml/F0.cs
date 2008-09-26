using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>
    /// Font 0
    /// </summary>
    public class F0 : XElement
    {
        public F0(object content)
            : base(TagFont.F0.Name, content)
        {
        }

        public F0(params object[] content)
            : base(TagFont.F0.Name, content)
        {
        }
    }
}
