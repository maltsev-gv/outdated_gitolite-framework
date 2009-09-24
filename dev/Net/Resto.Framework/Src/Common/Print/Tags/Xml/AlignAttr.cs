
using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>
    /// align attribute
    /// </summary>
    public class AlignAttr : XAttribute
    {
        public AlignAttr(string value)
            : base(TagTable.ALIGN_ATTRIBUTE, value)
        {
        }
    }
}
