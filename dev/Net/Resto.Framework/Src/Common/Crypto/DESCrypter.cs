using System.Xml;

namespace Resto.Framework.Common.Crypto
{
    public class DESCrypter : CrypterBase
    {
        public override byte[] CryptData(byte[] data)
        {
            throw new System.NotImplementedException();
        }

        public override byte[] EncryptData(byte[] data)
        {
            throw new System.NotImplementedException();
        }

        public override void WriteContainerInfo(XmlWriter writer)
        {
            throw new System.NotImplementedException();
        }

        public override CryptoAlgorithmType Algorithm
        {
            get { return CryptoAlgorithmType.DES; }
        }

        private DesSettings settings = new DesSettings();
        public override IXmlStored Settings
        {
            get { return settings; }
            set { settings = (DesSettings)value; }
        }
    }
}