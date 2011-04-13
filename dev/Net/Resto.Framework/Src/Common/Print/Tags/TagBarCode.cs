using System.Collections.Generic;
using System.Xml;
using Resto.CashServer.Agent.Print.VirtualTape;

namespace Resto.CashServer.Agent.Print.Tags
{
    /// <summary>
    /// Тэг, обрабатывающий штрихкод
    /// </summary>
    /// <remarks>
    /// Xml-тэг barcode может содержать внутри себя только текст.
    /// </remarks>
    public sealed class TagBarCode : TagBase
    {
        internal const string TagName = "barcode";
        public static readonly TagBarCode Instance;

        static TagBarCode()
        {
            Instance = new TagBarCode();
        }

        private TagBarCode() : base(TagName) { }

        public override void Format(ITape tape, XmlNode node, Dictionary<string, ITag> tags)
        {
            if (node.ChildNodes.Count != 1 || node.ChildNodes[0].NodeType != XmlNodeType.Text)
                return;

            var barCodeFont = tape.Fonts.BarCode;
            if (barCodeFont == null || !barCodeFont.IsSupported) 
                return;
            var oldFont = tape.CurrentFont;
            tape.SetFont(barCodeFont);
            tape.AppendLineWithoutFormatting(node.ChildNodes[0].Value + barCodeFont.EndEsc);
            tape.SetFont(oldFont);
        }
    }
}
