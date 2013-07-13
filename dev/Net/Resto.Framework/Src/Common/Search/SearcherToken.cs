using System;
using System.Globalization;
using Resto.Framework.Common.Phone;

namespace Resto.Framework.Common.Search
{
    /// <summary>
    /// Поисковый токен — элемент строки поиска, подготовленный для проверки поддерживаемыми способами.
    /// (Фактически, строка сплитится на токены по пробелам).
    /// </summary>
    internal sealed class SearcherToken
    {
        public string String { get; private set; }
        public string StringOnlyDigits { get; private set; }
        public string NormalizedPhone { get; private set; }
        public decimal Decimal { get; private set; }
        public decimal DecimalAbsLower { get; private set; }
        public decimal DecimalAbsUpper { get; private set; }
        public bool IsDecimal { get; private set; }
        public bool IsPhone { get; private set; }

        public SearcherToken(string searchString, bool needParseDecimal, bool needParseDigits, bool isPhone)
        {
            if (searchString == null)
            {
                searchString = string.Empty;
            }
            String = searchString;
            if (needParseDecimal)
            {
                try
                {
                    if (searchString.Length == 0 || (searchString[0] == '0' && searchString.Length != 1 && (searchString[1] != '.' || searchString[1] != ',')))
                        throw new FormatException("Decimals beginning with '0' are treated as strings (0.123 and 0 are decimal, but 0123 is not).");

                    string sd = searchString.Replace(',', '.');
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
                StringOnlyDigits = SearcherUtils.LeaveOnlyDigits(searchString);
            }
            if (isPhone)
            {
                NormalizedPhone = PhoneUtils.TryNormalize(searchString, CultureInfo.CurrentUICulture.Name);
                if (!string.IsNullOrEmpty(NormalizedPhone))
                {
                    IsPhone = true;
                }
            }
        }
    }
}
