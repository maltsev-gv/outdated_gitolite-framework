using System;

namespace Resto.Framework.Common
{
    public static class JSStringExtensions
    {
        public static string ReplaceQuotesInJSFormat(this string someString)
        {
            return someString
                .Replace("\"", "\\\"").Replace("'", "\\'").Replace(@"\""", @"\\""")
                .Replace(Environment.NewLine, "").Replace("\n", "").Replace("\r", "");
        }
    }
}
