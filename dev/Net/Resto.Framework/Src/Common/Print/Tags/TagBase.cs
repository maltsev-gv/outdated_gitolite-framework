using System.Collections.Generic;
using System.Xml;
using Resto.CashServer.Agent.Print.VirtualTape;

namespace Resto.CashServer.Agent.Print.Tags
{
    public abstract class TagBase : ITag
    {
        private readonly string TagName;
        public string Name
        {
            get { return TagName; }
        }

        protected TagBase (string name)
        {
            TagName = name;
        }

        public virtual void Format(ITape tape, XmlNode node, Dictionary<string, ITag> tags)
        {
            foreach (XmlNode childNode in node.ChildNodes)
            {
                if (childNode.NodeType == XmlNodeType.Element)
                {
                    tags[childNode.Name].Format(tape, childNode, tags);
                }
                else
                {
                    tape.AppendTextBlock(childNode.Value);
                }
            }
        }
    }
}