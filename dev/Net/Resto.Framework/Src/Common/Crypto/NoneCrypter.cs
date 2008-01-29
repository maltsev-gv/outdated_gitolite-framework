using System.Xml;

namespace Resto.Framework.Common.Crypto
{
    public class NoneCrypter : CrypterBase
    {
        public override byte[] CryptData(byte[] data)
        {
            return data;
        }

        public override byte[] EncryptData(byte[] data)
        {
            return data;
        }

        public override void WriteContainerInfo(XmlWriter writer)
        {            
        }

        public override CryptoAlgorithmType Algorithm
        {
            get { return CryptoAlgorithmType.None; }
        }

        public override IXmlStored Settings
        {
            get { return null; }
            set { return; }
        }
    }
}