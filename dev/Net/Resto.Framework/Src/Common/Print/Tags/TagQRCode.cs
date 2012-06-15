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
    /// Xml-тэг QRCode содержит текст, может содаржать атрибуты.
    /// </remarks>
    public sealed class TagQRCode : TagBase
    {
        internal const string TagName = "qrcode";
        internal const string AttributeSize = "size";
        internal const string AttributeCorrection = "correction";
        public static readonly TagQRCode Instance;

        static TagQRCode()
        {
            Instance = new TagQRCode();
        }

        private TagQRCode() : base(TagName) { }

        public override void Format(ITape tape, XmlNode node, Dictionary<string, ITag> tags)
        {
            if (node.ChildNodes.Count != 1 || node.ChildNodes[0].NodeType != XmlNodeType.Text)
                return;

            var qrCodeFont = tape.Fonts.QRCode;
            if (qrCodeFont == null || !qrCodeFont.IsSupported || qrCodeFont.ConvertToQRCode == null) 
                return;
            var oldFont = tape.CurrentFont;
            tape.SetFont(qrCodeFont);
            var size = (node.Attributes != null && node.Attributes[AttributeSize] != null) ? node.Attributes[AttributeSize].Value : null;
            var correction = (node.Attributes != null && node.Attributes[AttributeCorrection] != null) ? node.Attributes[AttributeCorrection].Value : null;
            tape.AppendLineWithoutFormatting(qrCodeFont.ConvertToQRCode(node.ChildNodes[0].Value, size, correction));
            
            tape.SetFont(oldFont);
        }
    }
}
