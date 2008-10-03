using System.Collections.Generic;
using System.Text;
using System.Xml;
using Resto.CashServer.Agent.Print.TextBlockFormatters;
using Resto.CashServer.Agent.Print.VirtualTape;

namespace Resto.CashServer.Agent.Print.Tags
{
    public class TagLiteral : TagBase
    {
        public static readonly TagLiteral Instance;

        static TagLiteral()
        {
            Instance = new TagLiteral();
        }

        private TagLiteral() : base("literal") { }

        public override void Format(ITape tape, XmlNode node, Dictionary<string, ITag> tags)
        {
            var str = new StringBuilder();
            foreach (XmlNode childNode in node.ChildNodes)
            {
                if (childNode.NodeType == XmlNodeType.Text)
                {
                    str.Append(childNode.Value);
                }
            }
            tape.AppendLineLiteral(str.ToString());
        }
    }
}
