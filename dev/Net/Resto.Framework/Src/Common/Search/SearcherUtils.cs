using System.Text;
using JetBrains.Annotations;

namespace Resto.Framework.Common.Search
{
    public static class SearcherUtils
    {
        /// <summary>
        /// Отфильтровать строку, оставив в ней только цифры.
        /// </summary>
        /// <param name="s">Исходная строка.</param>
        /// <returns>Отфильтрованная строка.</returns>
        [Pure]
        public static string LeaveOnlyDigits(this string s)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < s.Length; ++i)
                if (char.IsDigit(s[i]))
                    sb.Append(s[i]);
            return sb.ToString();
        }
    }
}
