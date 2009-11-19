
using System.Xml.Linq;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class TextCell : Cell
    {
        public TextCell(string text, params XAttribute[] attributes)
            : base(text, attributes)
        {
        }
    }
}
