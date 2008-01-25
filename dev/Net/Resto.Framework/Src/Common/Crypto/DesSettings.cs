using System.Xml;
using Resto.Framework.Common;
using Resto.Framework.Xml;

namespace Resto.Framework.Common.Crypto
{
    public sealed class DesSettings : IXmlStored
    {
        #region Field / Properties
        private byte[] key;
        public byte[] Key
        {
            get { return key; }
            set { key = value; }
        }
        #endregion

        #region IXmlStored Members

        /// <summary>
        /// Метод загрузки настроек из XmlNode
        /// </summary>
        /// <param name="settingsNode">узел настроек</param>
        public void Load(XmlNode settingsNode)
        {
            XmlNode node = settingsNode.SelectSingleNode(CryptoXmlConsts.desSettingsKey);
            // TODO : чтение ключа
        }

        /// <summary>
        /// Метод сохранения настроек в XML 
        /// </summary>
        /// <param name="settingsNode">Родительский узел настроек</param>
        public void Save(XmlNode settingsNode)
        {
            XmlNode node = XmlHelper.SetNode(settingsNode, CryptoXmlConsts.desSettingsKey, null);
            // TODO : запись ключа
        }

        #endregion
    }
}