using System;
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
        private readonly Type FormatterType;

        static TagFormatter ()
        {
            Cut = new TagFormatter("cut", typeof(CutFormatter));
            Split = new TagFormatter("split", typeof(SplitFormatter));
            Wrap = new TagFormatter("wrap", typeof(WrapFormatter));
        }

        private TagFormatter(string name, Type formatterType) : base(name)
        {
            FormatterType = formatterType;
        }

        public override void Format(ITape tape, XmlNode node, Dictionary<string, ITag> tags)
        {
            var oldFormatter = tape.TextBlockFormatter;
            var formatter = (ITextBlockFormatter)Activator.CreateInstance(FormatterType);
            tape.TextBlockFormatter = formatter;
            base.Format(tape, node, tags);
            tape.TextBlockFormatter = oldFormatter;
        }
    }
}
