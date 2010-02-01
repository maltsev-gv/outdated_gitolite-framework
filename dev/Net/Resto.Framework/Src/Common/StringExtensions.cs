using System;
using System.Collections.Generic;
using System.Text;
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
            if (pattern == null)
                throw new ArgumentNullException("pattern");

            return str.Match(new Regex(pattern));
        }

        public static bool Match([NotNull] this string str, [NotNull] Regex regex)
        {
            if (str == null)
                throw new ArgumentNullException("str");
            if (regex == null)
                throw new ArgumentNullException("regex");

            var match = regex.Match(str);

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

        public static string CapitalizeWords(this string str)
        {
            if (str == null)
                return null;
            string[] words = str.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return string.Join(" ", words.Select(word => word.Capitalize()).ToArray());
        }

        public static string Join([NotNull] this IEnumerable<string> items, [NotNull] string separator)
        {
            if (items == null)
                throw new ArgumentNullException("items");
            if (separator == null)
                throw new ArgumentNullException("separator");

            var sb = new StringBuilder();

            foreach (var item in items)
            {
                sb.Append(item).Append(separator);
            }

            return sb.Length == 0 ? string.Empty : sb.ToString(0, sb.Length - separator.Length);
        }

        public static string Join<TInput>([NotNull] this IEnumerable<TInput> items, [NotNull] string separator,
            [NotNull] Func<TInput, string> stringSelector)
        {
            if (items == null)
                throw new ArgumentNullException("items");
            if (separator == null)
                throw new ArgumentNullException("separator");
            if (stringSelector == null)
                throw new ArgumentNullException("stringSelector");

            var sb = new StringBuilder();

            foreach (var item in items.Select(stringSelector))
            {
                sb.Append(item).Append(separator);
            }

            return sb.Length == 0 ? string.Empty : sb.ToString(0, sb.Length - separator.Length);
        }
    }
}
