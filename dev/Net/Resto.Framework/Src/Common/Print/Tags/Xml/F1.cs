using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>
    /// Font 1
    /// </summary>
    public class F1 : XElement
    {
        public F1(object content)
            : base(TagFont.F1.Name, content)
        {
        }

        public F1(params object[] content)
            : base(TagFont.F1.Name, content)
        {
        }
    }
}
