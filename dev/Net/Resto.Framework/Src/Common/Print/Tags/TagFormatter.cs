using System.Collections.Generic;
using System.Xml;
using Resto.CashServer.Agent.Print.TextBlockFormatters;
using Resto.CashServer.Agent.Print.VirtualTape;

namespace Resto.CashServer.Agent.Print.Tags
{
    public class TagFormatter : TagBase
    {
        public readonly static TagFormatter Cut;
        public readonly static TagFormatter Split;
        public readonly static TagFormatter Wrap;

        private readonly ITextBlockFormatter Formatter;

        static TagFormatter ()
        {
            Cut = new TagFormatter("cut", CutFormatter.Instance);
            Split = new TagFormatter("split", SplitFormatter.Instance);
            Wrap = new TagFormatter("wrap", WrapFormatter.Instance);
        }

        private TagFormatter(string name, ITextBlockFormatter formatter) : base(name)
        {
            Formatter = formatter;
        }

        public override void Format(ITape tape, XmlNode node, Dictionary<string, ITag> tags)
        {
            var oldFormatter = tape.TextBlockFormatter;
            tape.TextBlockFormatter = Formatter;
            base.Format(tape, node, tags);
            tape.TextBlockFormatter = oldFormatter;
        }
    }
}
