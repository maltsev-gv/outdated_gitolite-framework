using System;
using System.Globalization;

namespace Resto.Framework.Common.Search
{
    /// <summary>
    /// Поисковый токен — элемент строки поиска, подготовленный для проверки поддерживамемыми способами.
    /// (Фактически, строка сплитится на токены по пробелам)
    /// </summary>
    internal class SearcherToken
    {
        public string String { get; private set; }
        public string StringOnlyDigits { get; private set; }
        public decimal Decimal { get; private set; }
        public decimal DecimalAbsLower { get; private set; }
        public decimal DecimalAbsUpper { get; private set; }
        public bool IsDecimal { get; private set; }

        public SearcherToken(string s, bool needParseDecimal, bool needParseDigits)
        {
            if (s == null)
            {
                s = string.Empty;
            }
            String = s;
            if (needParseDecimal)
            {
                try
                {
                    if (s.Length == 0 || (s[0] == '0' && s.Length != 1 && (s[1] != '.' || s[1] != ',')))
                        throw new FormatException("Decimals beginning with '0' are treated as strings (0.123 and 0 are decimal, but 0123 is not).");
                    
                    string sd = s.Replace(',', '.');
                    Decimal = decimal.Parse(sd,
                        NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                        CultureInfo.InvariantCulture);
                    int posDot = sd.IndexOf('.');
                    DecimalAbsLower = Math.Abs(Decimal);
                    DecimalAbsUpper = posDot != -1
                        ? DecimalAbsLower + 10m.Pow(posDot - sd.Length + 1)
                        : DecimalAbsLower + 1m;
                    IsDecimal = true;
                }
                catch
                {
                    IsDecimal = false;
                }
            }
            if (needParseDigits)
            {
                StringOnlyDigits = SearcherUtils.LeaveOnlyDigits(s);
            }
        }
    }
}
