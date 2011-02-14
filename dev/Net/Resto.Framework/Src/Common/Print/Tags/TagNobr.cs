using System.Collections.Generic;
using System.Xml;
using Resto.CashServer.Agent.Print.VirtualTape;

namespace Resto.CashServer.Agent.Print.Tags
{
    public sealed class TagNobr : TagBase
    {
        public static readonly TagNobr Instance;

        static TagNobr()
        {
            Instance = new TagNobr();
        }

        private TagNobr() : base("nobr") { }

        public override void Format(ITape tape, XmlNode node, Dictionary<string, ITag> tags)
        {
            tape.AppendTextBlock("\u00A0");
        }
    }
}
