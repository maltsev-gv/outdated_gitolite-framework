using System.Collections.Generic;
using System.Xml;
using Resto.CashServer.Agent.Print.Alignment;
using Resto.CashServer.Agent.Print.VirtualTape;

namespace Resto.CashServer.Agent.Print.Tags
{
    public class TagAlign : TagBase
    {
        public readonly static TagAlign Center;
        public readonly static TagAlign Justify;
        public readonly static TagAlign Left;
        public readonly static TagAlign Right;

        private readonly IAlign Align;

        static TagAlign()
        {
            Center = new TagAlign("center", AlignCenter.Instance);
            Justify = new TagAlign("justify", AlignJustify.Instance);
            Left = new TagAlign("left", AlignLeft.Instance);
            Right = new TagAlign("right", AlignRight.Instance);
        }

        private TagAlign(string name, IAlign align) : base(name)
        {
            Align = align;
        }

        public override void Format(ITape tape, XmlNode node, Dictionary<string, ITag> tags)
        {
            var oldAlign = tape.Align;
            tape.SetAlign(Align);
            base.Format(tape, node, tags);
            tape.SetAlign(oldAlign);
        }
    }
}
