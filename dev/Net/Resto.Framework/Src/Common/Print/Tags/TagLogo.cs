using System;
using System.Collections.Generic;
using System.Xml;
using Resto.CashServer.Agent.Print.VirtualTape;

namespace Resto.CashServer.Agent.Print.Tags
{
    /// <summary>
    /// Тэг, обрабатывающий логотип
    /// </summary>
    /// <remarks>
    /// Xml-тэг logo может содержать внутри себя только число.
    /// </remarks>
    public sealed class TagLogo : TagBase
    {
        internal const string TagName = "logo";
        public static readonly TagLogo Instance;

        static TagLogo()
        {
            Instance = new TagLogo();
        }

        private TagLogo() : base(TagName) { }

        public override void Format(ITape tape, XmlNode node, Dictionary<string, ITag> tags)
        {
            if (node.ChildNodes.Count != 1 || node.ChildNodes[0].NodeType != XmlNodeType.Text)
                return;

            var logoFont = tape.Fonts.Logo;
            if (logoFont == null || !logoFont.IsSupported) 
                return;
            var oldFont = tape.CurrentFont;
            tape.SetFont(logoFont);
            var logoId = Convert.ToInt32(node.ChildNodes[0].Value);
            //допустимо число от 1 до 255, поэтому не используем Encoding
            tape.AppendLineWithoutFormatting(Convert.ToChar(logoId) + logoFont.EndEsc);
            tape.SetFont(oldFont);
        }
    }
}
