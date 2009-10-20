using System;
using System.Text;
using System.Text.RegularExpressions;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public static class StringExtensions
    {
        public static bool IsNullOrEmpty(this string str)
        {
            return string.IsNullOrEmpty(str);
        }

        public static bool IsNullOrEmpty(this string str, bool trim)
        {
            if (str == null)
                return true;

            return (trim ? str.Trim().Length : str.Length) == 0;
        }

        public static bool Match([NotNull] this string str, [NotNull] string pattern)
        {
            if (str == null)
                throw new ArgumentNullException("str");
            if (pattern == null)
                throw new ArgumentNullException("pattern");

            var match = new Regex(pattern).Match(str);

            return match.Success &&
                   match.Index == 0 &&
                   match.Length == str.Length;
        }

        public static string Capitalize([NotNull] this string str)
        {
            if (str == null)
                throw new ArgumentNullException("str");

            if (str.Length == 0)
                return string.Empty;

            var result = str.ToLowerInvariant();
            return char.ToUpperInvariant(result[0]) + result.Substring(1);
        }

        public static string SetLength(this string number, int length)
        {
            return SetLength(number, length, ' ');
        }

        public static string SetLength(this string number, int length, char symbol)
        {
            StringBuilder sb = new StringBuilder(number);
            if (sb.Length < length)
            {
                sb.Insert(0, new string(symbol, length - sb.Length));
            }
            else if (sb.Length > length)
            {
                sb.Remove(0, sb.Length - length);
            }
            return sb.ToString();
        }
    }
}
