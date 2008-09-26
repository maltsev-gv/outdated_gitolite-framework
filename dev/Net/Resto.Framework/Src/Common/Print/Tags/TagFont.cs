using System;
using System.Collections.Generic;
using System.Xml;
using Resto.CashServer.Agent.Print.VirtualTape;

namespace Resto.CashServer.Agent.Print.Tags
{
    public class TagFont : TagBase
    {
        public readonly static TagFont F0;
        public readonly static TagFont F1;
        public readonly static TagFont F2;

        private readonly Func<ITape, Font> GetFontMethod;

        static TagFont()
        {
            F0 = new TagFont("f0", tape => tape.Fonts.Font0);
            F1 = new TagFont("f1", tape => tape.Fonts.Font1);
            F2 = new TagFont("f2", tape => tape.Fonts.Font2);
        }

        private TagFont(string name, Func<ITape, Font> getFontMethod)
            : base(name)
        {
            GetFontMethod = getFontMethod;
        }

        public override void Format(ITape tape, XmlNode node, Dictionary<string, ITag> tags)
        {
            var oldFormatter = tape.CurrentFont;
            tape.SetFont(GetFontMethod(tape));
            base.Format(tape, node, tags);
            tape.SetFont(oldFormatter);
        }
    }
}
