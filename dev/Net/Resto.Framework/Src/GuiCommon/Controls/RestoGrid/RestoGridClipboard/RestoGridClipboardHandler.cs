using System;
using System.IO;
using Resto.Framework.Common.XmlSerialization;
using Resto.Framework.Common.XmlSerialization.DeserializationContexts;
using Resto.Framework.Common.XmlSerialization.SerializationContexts;
using Resto.Framework.Data;
using System.Windows.Forms;
using System.Xml;

namespace Resto.Framework.UI.Common
{
    [Serializable]
    public class RestoGridXMLClipBoard
    {
        public string XmlString { get; set; }

        public RestoGridXMLClipBoard() { }

        public RestoGridXMLClipBoard(string xmlDoc)
        {
            XmlString = xmlDoc;
        }
    }

    public class RestoGridClipboardHandler : IRestoClipboard
    {
        #region IRestoClipboard Members
        public void CopyToClipboard(RestoClipboardData data)
        {
            var xmlText = Serializer.GetXmlText(data, new DefaultSerializationContext(true), SerializationFormatSettings.Default);
            var xmlData = new RestoGridXMLClipBoard(xmlText);
            Clipboard.SetDataObject(xmlData);
        }

        public RestoClipboardData LoadFromClipboard()
        {
            var clipboardData = Clipboard.GetDataObject();
            if (clipboardData.GetDataPresent(typeof(RestoGridXMLClipBoard)))
            {
                var xmlString = (RestoGridXMLClipBoard)clipboardData.GetData(typeof(RestoGridXMLClipBoard));
                return Serializer.Deserialize<RestoClipboardData>(
                    new XmlTextReader(new StringReader(xmlString.XmlString)),
                    new SimpleDeserializationContext(EntityManager.EntitiesProvider, true),
                    true);
            }
            return null;
        }
        #endregion
    }
}