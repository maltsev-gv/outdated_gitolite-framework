using System;
using System.Collections.Generic;
using System.Xml;
using Resto.Framework.Common.Print.Tags.Xml;
using Resto.Framework.Common.Print.VirtualTape;
using Resto.Framework.Common.Print.VirtualTape.Fonts;

namespace Resto.Framework.Common.Print.Tags
{
    public sealed class TagFont : TagBase
    {
        public readonly static TagFont F0;
        public readonly static TagFont F1;
        public readonly static TagFont F2;

        private readonly Func<ITape, Font> GetFontMethod;

        static TagFont()
        {
            F0 = new TagFont(FontAttrValue.F0, tape => tape.Fonts.Font0);
            F1 = new TagFont(FontAttrValue.F1, tape => tape.Fonts.Font1);
            F2 = new TagFont(FontAttrValue.F2, tape => tape.Fonts.Font2);
        }

        private TagFont(FontAttrValue value, Func<ITape, Font> getFontMethod)
            : base(value.GetName())
        {
            GetFontMethod = getFontMethod;
        }

        public override void Format(ITape tape, XmlNode node, Dictionary<string, ITag> tags)
        {
            var oldFont = tape.CurrentFont;
            tape.SetFont(GetFontMethod(tape));
            base.Format(tape, node, tags);
            tape.SetFont(oldFont);
        }
    }
}
