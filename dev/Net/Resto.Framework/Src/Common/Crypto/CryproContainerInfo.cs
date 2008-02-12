using System;

namespace Resto.Framework.Common.Crypto
{
    [Serializable]
    public sealed class CryptoContainerInfo
    {
        private int version;
        public int Version
        {
            get { return version; }
            internal set { version = value; }
        }

        private string ownerTypeStr;
        public string OwnerTypeStr
        {
            get { return ownerTypeStr; }
            internal set { ownerTypeStr = value; }
        }

        private DateTime created;
        public DateTime Created
        {
            get { return created; }
            internal set { created = value; }
        }

        private CryptoAlgorithmType algorithm;
        public CryptoAlgorithmType Algorithm
        {
            get { return algorithm; }
            internal set { algorithm = value; }
        }

        private byte[] data;
        public byte[] Data
        {
            get { return data; }
            internal set { data = value; }
        }

        private int length;
        public int Length
        {
            get { return length; }
            internal set { length = value; }
        }

        private uint crc32;
        public uint Crc32
        {
            get { return crc32; }
            internal set { crc32 = value; }
        }

        private string metadataStr;
        public string MetadataStr
        {
            get { return metadataStr; }
            internal set { metadataStr = value; }
        }

        private string cryptoSettingsStr;
        public string CryptoSettingsStr
        {
            get { return cryptoSettingsStr; }
            internal set { cryptoSettingsStr = value; }
        }

        public bool ValidateData(out string error)
        {
            if ((data == null) || (data.Length == 0))
            {
                error = "Container has not data.";
                return false;
            }

            if (data.Length != Length)
            {
                error = String.Format("Saved data size ({0}) not equal actual data size ({1}).", 
                    data.Length, Length);
                return false;
            }

            if (Crc32 != Crc32Helper.CalcCrc32(data, 0, data.Length))
            {
                error = "Data section corrupted (crc checking failed).";
                return false;
            }

            error = null;
            return true;
        }
    }
}