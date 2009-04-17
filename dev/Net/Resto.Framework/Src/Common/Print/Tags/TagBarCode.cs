using System;
using System.Collections.Generic;
using System.Xml;
using Resto.CashServer.Agent.Print.VirtualTape;

namespace Resto.CashServer.Agent.Print.Tags
{
    /// <summary>
    /// xml-тэг штрих-код
    /// </summary>
    public class TagBarCode : TagBase
    {
        public static readonly TagBarCode Instance;
        private const string InvalidBarcode = "Invalid BarCode";

        static TagBarCode()
        {
            Instance = new TagBarCode();
        }

        private TagBarCode() : base("barcode") { }

        public override void Format(ITape tape, XmlNode node, Dictionary<string, ITag> tags)
        {
            if (node.ChildNodes.Count != 1 || node.ChildNodes[0].NodeType != XmlNodeType.Text)
                throw new ArgumentException(InvalidBarcode);

            var barCodeFont = tape.Fonts.BarCode;
            var oldFont = tape.CurrentFont;
            if (barCodeFont != null && barCodeFont.IsSupported)
            {
                tape.SetFont(barCodeFont);
                tape.AppendLineWithoutFormatting("01234_" + node.ChildNodes[0].Value + barCodeFont.EndEsc);
                tape.SetFont(oldFont);
            }
        }
    }
}
