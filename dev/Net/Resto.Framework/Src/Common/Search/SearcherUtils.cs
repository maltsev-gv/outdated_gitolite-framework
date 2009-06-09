using System.Text;

namespace Resto.Framework.Common.Search
{
    internal static class SearcherUtils
    {
        private static readonly StringBuilder sb = new StringBuilder();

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
