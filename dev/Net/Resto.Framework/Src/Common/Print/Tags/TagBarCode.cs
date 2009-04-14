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
        internal const string BARCODE_ATTRIBUTE = "barcodeData";

        public static readonly TagBarCode Instance;

        static TagBarCode()
        {
            Instance = new TagBarCode();
        }

        private TagBarCode()
            : base("barcode")
        {
        }

        public override void Format(ITape tape, XmlNode node, Dictionary<string, ITag> tags)
        {
            tape.AddBarCode(node.Attributes[BARCODE_ATTRIBUTE].Value);
        }
    }
}
