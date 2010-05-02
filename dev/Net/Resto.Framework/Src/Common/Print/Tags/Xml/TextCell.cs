using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class TextCell : Cell
    {
        public TextCell(string text, params XAttribute[] attributes)
            : base(text, attributes)
        {}

        public TextCell(string text, int colSpan)
            : base(text, new ColSpanAttr(colSpan))
        {}
    }
}
