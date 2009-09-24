using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    /// <summary>
    /// font attribute
    /// </summary>
    public class FontAttr : XAttribute
    {
        public FontAttr(string value)
            : base(TagTable.FONT_ATTRIBUTE, value)
        {
        }
    }
}
