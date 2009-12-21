using System;
using System.Text.RegularExpressions;
using JetBrains.Annotations;
using System.Linq;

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

        /// <summary>
        /// Получить строку указанной длины из исходной с выравниванием по концу строки.
        /// </summary>
        /// <remarks>
        /// Если базовая строка короче требуемой длины, то слева добавляются символы ' '. Если базовая строка длиннее,
        /// то берется подстрока необходимой длинны справа.
        /// </remarks>
        /// <param name="str">Базовая строка.</param>
        /// <param name="length">Желаемая длинна строки.</param>
        /// <returns>Полученная строка.</returns>
        public static string FitEnd(this string str, int length)
        {
            return FitEnd(str, length, ' ');
        }

        /// <summary>
        /// Получить строку указанной длины из исходной с выравниванием по концу строки.
        /// </summary>
        /// <remarks>
        /// Если базовая строка короче требуемой длины, то слева добавляются символы. Если базовая строка длиннее,
        /// то берется подстрока необходимой длинны справа.
        /// </remarks>
        /// <param name="str">Базовая строка.</param>
        /// <param name="length">Желаемая длинна строки.</param>
        /// <param name="symbol">Символ для подстановки недостающих символов.</param>
        /// <returns>Полученная строка.</returns>
        public static string FitEnd(this string str, int length, char symbol)
        {
            return str.Length < length ? str.PadLeft(length, symbol) : str.Substring(str.Length - length, length);
        }

        public static string TrimSafe(this string str)
        {
            return str == null ? null : str.Trim();
        }

        public static string CaptitalizeWords(this string str)
        {
            if (str == null)
                return null;
            string[] words = str.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return string.Join(" ", words.Select(word => word.Capitalize()).ToArray());
        }
    }
}
