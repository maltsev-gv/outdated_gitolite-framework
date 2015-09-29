using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resto.Framework.Src.Common
{
    /// <summary>
    /// Класс конвертации long - string, причем string содержит только те символы,
    /// которые удобно вводить (без буквы "o", "l", "i").
    /// Символ "z" тоже исключен и используется в качестве разделителя.
    /// long конвертируется по основанию 33 (33 символа).
    /// </summary>
    /// TODO Добавить как часть фреймворка (т.к. используется в бизе).
    public static class HumanFriendlyEncoder
    {
        private const string dictionary = "0123456789abcdefghijkmnpqrstuvwxy";
        private const string separator = "z";

        private static int Decode(string s)
        {
            var length = dictionary.Length;
            var num = 0;

            foreach (var ch in s.ToCharArray())
            {
                num *= length;
                num += dictionary.IndexOf(ch);
            }
            return num;
        }

        public static List<int> DecodeInList(string s)
        {
            return s.Split(separator.ToCharArray()).Select(Decode).ToList();
        }

        public static string Encode(int num)
        {
            var length = dictionary.Length;
            var sb = new StringBuilder();
            while (num != 0)
            {
                sb.Append(dictionary.ToCharArray()[(int)(num % length)]);
                num /= length;
            }
            var array = sb.ToString().ToCharArray();
            Array.Reverse(array);
            return new string(array);
        }

        public static string Encode(params int[] ints)
        {
            var result = string.Empty;
            ints.ForEach(el =>
            {
                result += Encode(el) + separator;
            });
            return result.Trim(separator.ToCharArray());
        }
    }
}
