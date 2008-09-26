using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>
    /// Root doc tag
    /// </summary>
    public class Doc : XElement
    {
        public Doc(object content)
            : base(TagDoc.Instance.Name, content)
        {
        }

        public Doc(params object[] content)
            : base(TagDoc.Instance.Name, content)
        {
        }
    }
}
