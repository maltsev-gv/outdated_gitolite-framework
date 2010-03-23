using System;
using System.Security.Cryptography;
using System.Text;

namespace Resto.Framework.Common
{
    public static class MathUtil
    {
        private const int base10 = 10;
        private const int asciiDiff = 48;
        private static readonly char[] hexDigits = "0123456789abcdef".ToCharArray();
        private static readonly char[] cHexa = new[] { 'A', 'B', 'C', 'D', 'E', 'F' };
        private static readonly int[] iHexaNumeric = new[] { 10, 11, 12, 13, 14, 15 };
        private static int[] iHexaIndices = new[] { 0, 1, 2, 3, 4, 5 };

        public static string HexSHA1(string str)
        {
            SHA1 sha = new SHA1CryptoServiceProvider();
            byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(str));
            return ToHexString(hash);
        }

        public static string ToHexString(byte[] hash)
        {
            var hashStr = new char[hash.Length * 2];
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
            var array = new byte[(slen + 1) / 2];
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


        public static string DecimalToBase(Int64 iDec, int numbase)
        {
            string strBin = "";
            var result = new int[64];
            int MaxBit = 64;
            for (; iDec > 0; iDec /= numbase)
            {
                var rem = (int)(iDec % numbase);
                result[--MaxBit] = rem;
            }
            for (int i = 0; i < result.Length; i++)
                if ((int)result.GetValue(i) >= base10)
                    strBin += cHexa[(int)result.GetValue(i) % base10];
                else
                    strBin += result.GetValue(i);
            strBin = strBin.TrimStart(new[] { '0' });
            return strBin;
        }

        public static int BaseToDecimal(string sBase, int numbase)
        {
            int dec = 0;
            int b;
            int iProduct = 1;
            string sHexa = "";
            if (numbase > base10)
                for (int i = 0; i < cHexa.Length; i++)
                    sHexa += cHexa.GetValue(i).ToString();
            for (int i = sBase.Length - 1; i >= 0; i--, iProduct *= numbase)
            {
                string sValue = sBase[i].ToString();
                if (sValue.IndexOfAny(cHexa) >= 0)
                    b = iHexaNumeric[sHexa.IndexOf(sBase[i])];
                else
                    b = sBase[i] - asciiDiff;
                dec += (b * iProduct);
            }
            return dec;
        }
    }
}