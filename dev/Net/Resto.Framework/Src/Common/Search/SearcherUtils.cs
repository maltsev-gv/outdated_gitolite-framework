using System.Text;

namespace Resto.Framework.Common.Search
{
    internal static class SearcherUtils
    {
        private static readonly StringBuilder sb = new StringBuilder();

        /// <summary>
        /// Отфильтровать строку, оставив в ней только цифры.
        /// </summary>
        /// <param name="s">Исходная строка.</param>
        /// <returns>Отфильтрованная строка.</returns>
        public static string LeaveOnlyDigits(string s)
        {
            sb.Length = 0;
            for (int i = 0; i < s.Length; ++i)
                if (char.IsDigit(s[i]))
                    sb.Append(s[i]);
            return sb.ToString();
        }
    }
}
