using System;
using System.Collections.Generic;
using System.Xml;
using Resto.CashServer.Agent.Print.Tags.Xml;
using Resto.CashServer.Agent.Print.VirtualTape;

namespace Resto.CashServer.Agent.Print.Tags
{
    /// <summary>
    /// Тэг, обрабатывающий штрихкод
    /// </summary>
    /// <remarks>
    /// Xml-тэг barcode может содержать внутри себя только текст.
    /// </remarks>
    public class TagBarCode : TagBase
    {
        public static readonly TagBarCode Instance;
        private const string InvalidBarcode = "Invalid BarCode";

        static TagBarCode()
        {
            Instance = new TagBarCode();
        }

        private TagBarCode() : base(FontAttrValue.BarCode.GetName()) { }

        public override void Format(ITape tape, XmlNode node, Dictionary<string, ITag> tags)
        {
            if (node.ChildNodes.Count != 1 || node.ChildNodes[0].NodeType != XmlNodeType.Text)
                throw new ArgumentException(InvalidBarcode);

            var barCodeFont = tape.Fonts.BarCode;
            if (barCodeFont != null && barCodeFont.IsSupported)
            {
                Font oldFont = tape.CurrentFont;
                tape.SetFont(barCodeFont);
                tape.AppendLineWithoutFormatting(node.ChildNodes[0].Value + barCodeFont.EndEsc);
                tape.SetFont(oldFont);
            }
        }
    }
}
