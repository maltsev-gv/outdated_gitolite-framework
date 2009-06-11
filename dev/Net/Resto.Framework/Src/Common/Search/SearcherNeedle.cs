using System;
using System.Globalization;

namespace Resto.Framework.Common.Search
{
    /// <summary>
    /// "Иголка" — элемент строки поиска, подготовленный для проверки поддерживамемыми способами.
    /// </summary>
    /// <typeparam name="TObj">Класс объектов, по которым производится поиск.</typeparam>
    internal class SearcherNeedle<TObj>
    {
        public string String { get; private set; }
        public string StringOnlyDigits { get; private set; }
        public decimal Decimal { get; private set; }
        public decimal DecimalAbsLower { get; private set; }
        public decimal DecimalAbsUpper { get; private set; }
        public bool IsDecimal { get; private set; }

        public SearcherNeedle(SearcherAlgorithm<TObj> alg, string s)
        {
            if (s == null)
            {
                s = "";
            }
            String = s;
            if (alg.NeedParseDecimal)
            {
                try
                {
                    if (s.Length == 0 || s[0] == '0')
                        throw new FormatException("Decimals beginning with '0' are treated as strings");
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
            if (alg.NeedParseDigits)
            {
                StringOnlyDigits = SearcherUtils.LeaveOnlyDigits(s);
            }
        }
    }
}
