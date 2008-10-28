using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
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
            string xmlText = XMLConverter.GetXmlText(data, new ZeroWriteContext());
            RestoGridXMLClipBoard xmlData = new RestoGridXMLClipBoard(xmlText);
            Clipboard.SetDataObject(xmlData);
        }

        public RestoClipboardData LoadFromClipboard()
        {
            IDataObject clipboardData = Clipboard.GetDataObject();
            if (clipboardData.GetDataPresent(typeof(RestoGridXMLClipBoard)))
            {
                RestoGridXMLClipBoard xmlString = (RestoGridXMLClipBoard)clipboardData.GetData(typeof(RestoGridXMLClipBoard));
                return XMLConverter.ParseXml<RestoClipboardData>(
                    new XmlTextReader(new StringReader(xmlString.XmlString)),
                    new ZeroEntitiesCache(EntityManager.INSTANCE),
                    true);
            }
            return null;
        }

        #endregion
    }
}
