using System;

namespace Resto.Framework.Common
{
    public static class GuidGenerator
    {
        public static Guid Next()
        {
            return Guid.NewGuid();
        }

        public static Guid ParseGuid(string text)
        {
            if (text[0] == '\'')
            {
                byte[] arr = new byte[16];
                if (text.Length > 17)
                {
                    throw new RestoException("Too long custom uuid string: " + text);
                }
                for (int i = 1; i < text.Length - 1; i++)
                {
                    char c = text[i];
                    if ((c & 0xFF) != c)
                    {
                        throw new RestoException("Char out of range: '" + c + "'");
                    }
                    arr[i] = (byte)c;
                }
                return new Guid(arr);
            }
            else
            {
                return new Guid(text);
            }
        }

        public static string FormatGuid(Guid id)
        {
            return id.ToString();
        }
    }
}