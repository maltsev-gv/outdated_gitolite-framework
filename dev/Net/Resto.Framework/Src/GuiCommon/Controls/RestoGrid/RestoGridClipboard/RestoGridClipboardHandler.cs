using System;
using System.IO;
using Resto.Framework.Data;
using Resto.Framework.Xml;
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
            var xmlText = XMLConverter.GetXmlText(data, new WriteContext(true), XmlFormatSettings.Default);
            var xmlData = new RestoGridXMLClipBoard(xmlText);
            Clipboard.SetDataObject(xmlData);
        }

        public RestoClipboardData LoadFromClipboard()
        {
            var clipboardData = Clipboard.GetDataObject();
            if (clipboardData.GetDataPresent(typeof(RestoGridXMLClipBoard)))
            {
                var xmlString = (RestoGridXMLClipBoard)clipboardData.GetData(typeof(RestoGridXMLClipBoard));
                return XMLConverter.ParseXml<RestoClipboardData>(
                    new XmlTextReader(new StringReader(xmlString.XmlString)),
                    new SimpleEntitiesCache(EntityManager.INSTANCE, true),
                    true);
            }
            return null;
        }
        #endregion
    }
}