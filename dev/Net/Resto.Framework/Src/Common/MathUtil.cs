using System.Security.Cryptography;
using System.Text;

namespace Resto.Framework.Common
{
    public static class MathUtil
    {
        private static readonly char[] hexDigits = "0123456789abcdef".ToCharArray();

        public static string HexSHA1(string str)
        {
            SHA1 sha = new SHA1CryptoServiceProvider();
            byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(str));
            return ToHexString(hash);
        }

        public static string ToHexString(byte[] hash)
        {
            char[] hashStr = new char[hash.Length * 2];
            for (int i = 0; i < hash.Length; i++)
            {
                byte b = hash[i];
                hashStr[i * 2] = hexDigits[b / 16];
                hashStr[i * 2 + 1] = hexDigits[b % 16];
            }
            return new string(hashStr);
        }

        public static byte[] FromHexString(string str)
        {
            int slen = str.Length;
            byte[] array = new byte[(slen + 1) / 2];
            for (int i = 0; i < array.Length; i++)
            {
                byte b = hexValue(str[slen - i * 2 - 1]);
                if (slen - i - 2 >= 0)
                {
                    b += (byte)(hexValue(str[slen - i * 2 - 2]) << 4);
                }
                array[array.Length - i - 1] = b;
            }
            return array;
        }

        private static byte hexValue(char c)
        {
            if (c >= '0' && c <= '9') return (byte)(c - '0');
            if (c >= 'a' && c <= 'f') return (byte)(c - 'a' + 10);
            if (c >= 'A' && c <= 'F') return (byte)(c - 'A' + 10);
            throw new RestoException("Illegal hex digit: " + c);
        }
    }

}