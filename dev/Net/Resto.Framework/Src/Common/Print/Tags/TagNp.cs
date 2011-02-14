using System.Collections.Generic;
using System.Xml;
using Resto.CashServer.Agent.Print.VirtualTape;

namespace Resto.CashServer.Agent.Print.Tags
{
    public sealed class TagNp : TagBase
    {
        public static readonly TagNp Instance;

        static TagNp()
        {
            Instance = new TagNp();
        }

        private TagNp() : base("np") { }

        public override void Format(ITape tape, XmlNode node, Dictionary<string, ITag> tags)
        {
            tape.NewParagraph();
        }
    }
}
