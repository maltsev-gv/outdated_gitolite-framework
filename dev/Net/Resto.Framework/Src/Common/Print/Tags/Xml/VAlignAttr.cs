using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>
    /// vertical align attribute
    /// </summary>
    public class VAlignAttr : XAttribute
    {
        public VAlignAttr(string value)
            : base(TagTable.VALIGN_ATTRIBUTE, value)
        {
        }
    }
}
