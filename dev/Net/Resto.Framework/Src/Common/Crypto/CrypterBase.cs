using System.Xml;

namespace Resto.Framework.Common.Crypto
{
    public abstract class CrypterBase
    {
        public abstract CryptoAlgorithmType Algorithm { get; }

        public abstract byte[] CryptData(byte[] data);

        public abstract byte[] EncryptData(byte[] data);

        public abstract void WriteContainerInfo(XmlWriter writer);

        public abstract IXmlStored Settings { get; set; }

    }
}