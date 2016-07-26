using System;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text.RegularExpressions;
using JetBrains.Annotations;

namespace Resto.Framework.Common.Phone
{
    public class PhoneUtils
    {
        public const string PhoneRegexString =
            @"^(8|\+?\d{1,3})? ?\(?(\d{3})\)? ?(\d{3})[ -]?(\d{2})[ -]?(\d{2})$";

        private const string PhoneWithoutCountryCodeRegexString =
            @"^\(?(\d{3})\)? ?(\d{3})[ -]?(\d{2})[ -]?(\d{2})$";

        private const string UncompletedPhoneRegexString =
            @"^(8|\+?\d{1,3})? ?\(?(\d{0,3})\)? ?(\d{0,3})[ -]?(\d{0,2})[ -]?(\d{0,2})$";

        private const string ShortPhoneRegexString =
            @"^(\+\d{1,3})? ?(\d{0,3})[ -]?(\d{1,2})[ -]?(\d{2})$";

        private static readonly Regex PhoneRegex = new Regex(PhoneRegexString, RegexOptions.Compiled | RegexOptions.Singleline);
        private static readonly Regex PhoneWithoutCountryCodeRegex = new Regex(PhoneWithoutCountryCodeRegexString,
            RegexOptions.Compiled | RegexOptions.Singleline);

        private static readonly Regex UncompletedPhoneRegex = new Regex(UncompletedPhoneRegexString,
                                                                        RegexOptions.Compiled | RegexOptions.Singleline);
        private static readonly Regex ShortPhoneRegex = new Regex(ShortPhoneRegexString, RegexOptions.Compiled | RegexOptions.Singleline);

        /// <summary>
        /// Нормализует телефонный номер <paramref name="phone"/>: нормализует код страны, а также убирает дефисы, пробелы
        /// </summary>
        /// <param name="phone">Телефонный номер для нормализации</param>
        [NotNull]
        public static string Normalize([NotNull] string phone, [NotNull] string cultureName)
        {
            Contract.Requires(IsMatch(phone));
            Contract.Requires(!string.IsNullOrEmpty(phone));
            Contract.Requires(!string.IsNullOrEmpty(cultureName));

            var match = PhoneRegex.Match(phone);
            var countryCode = match.Groups[1];
            return GetNormalizedCountryCode(countryCode.Value, cultureName) +
                   match.Groups.Cast<Group>().Where(g => g.Success).Skip(2).Select(g => g.Value).Join("");
        }

        /// <summary>
        /// Пытается нормализовать строку <paramref name="phone"/>.
        /// </summary>
        /// <param name="phone">Строка, подлежащая нормализации</param>
        /// <returns>Нормализованный номер телефона в случае удачи, null в противном случае.</returns>
        [CanBeNull]
        public static string TryNormalize([NotNull] string phone, [NotNull] string cultureName)
        {
            Contract.Requires(!string.IsNullOrEmpty(phone));
            Contract.Requires(!string.IsNullOrEmpty(cultureName));

            var match = UncompletedPhoneRegex.Match(phone);
            if (match.Success && match.Groups.Count > 1)
            {
                var countryCode = match.Groups[1];
                return GetNormalizedCountryCode(countryCode.Value, cultureName) +
                       match.Groups.Cast<Group>().Where(g => g.Success).Skip(2).Select(g => g.Value).Join("");
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Если номер <paramref name="phone"/> проходит валидацию в международном формате, то нормализует его.
        /// Иначе рассматривает <paramref name="phone"/> как короткий номер и пытается нормализовать.
        /// </summary>
        /// <param name="phone">Телефонный номер, подлежащий нормализации</param>
        /// <param name="cultureName">Имя текущей культура</param>
        /// <param name="cityCode">Телефонный код города</param>
        /// <param name="cafeSetupCountryCode">Код страны</param>
        [NotNull]
        public static string Normalize([NotNull] string phone, [NotNull] string cultureName,
                                       [CanBeNull] string cityCode, [CanBeNull] string cafeSetupCountryCode)
        {
            if (IsMatch(phone))
            {
                return Normalize(phone, cultureName);
            }
            if (IsMatchNumberWithoutCountryCode(phone))
            {
                var result = NormalizeNumberWithoutCountryCode(phone, cultureName, cafeSetupCountryCode);
                if (IsMatch(result))
                    return result;
            }
            if (IsMatchShortNumber(phone))
            {
                if (!string.IsNullOrWhiteSpace(cityCode) && !string.IsNullOrWhiteSpace(cafeSetupCountryCode))
                {
                    var result = NormalizeShortNumber(phone, cultureName, cityCode, cafeSetupCountryCode);
                    if (IsMatch(result))
                        return result;
                }
            }
            return phone.TrimSafe();
        }

        public static string NormalizeWithCountryCodeReplacement([NotNull] string phone, [NotNull] string cultureName,
            [CanBeNull] string cityCode, [CanBeNull] string cafeSetupCountryCode, [NotNull] string countryCodeReplacement)
        {
            var normalizedPhone = Normalize(phone, cultureName, cityCode, cafeSetupCountryCode);
            var normalizedCountryCode = GetNormalizedCountryCode(cafeSetupCountryCode, cultureName);
            if (normalizedCountryCode != null && normalizedPhone.StartsWith(normalizedCountryCode))
            {
                return countryCodeReplacement + normalizedPhone.Substring(normalizedCountryCode.Length);
            }
            return normalizedPhone;
        }

        /// <summary>
        /// Возвращает признак того, является ли номер <paramref name="phone"/> валидным телефонным номером 
        /// в международном формате либо коротким номером (при условии, что задан код города и страны).
        /// </summary>
        /// <param name="phone">Телефонный номер, подлежащий валидации</param>
        /// <param name="cultureName">Имя текущей культура</param>
        /// <param name="cityCode">Телефонный код города</param>
        /// <param name="cafeSetupCountryCode">Код страны</param>
        public static bool Validate([CanBeNull] string phone, [NotNull] string cultureName,
                                    [CanBeNull] string cityCode, [CanBeNull] string cafeSetupCountryCode)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                return false;
            }
            else if (IsMatch(phone))
            {
                return true;
            }
            else if (IsMatchNumberWithoutCountryCode(phone))
            {
                return true;
            }
            else if (IsMatchShortNumber(phone))
            {
                return !cafeSetupCountryCode.IsNullOrWhiteSpace() && !cityCode.IsNullOrWhiteSpace() &&
                       cityCode.Split(';').Count() == 1 &&
                       IsMatch(NormalizeShortNumber(phone, cultureName, cityCode, cafeSetupCountryCode));
            }
            return false;
        }

        /// <summary>
        /// Возвращает признак того, что строка <paramref name="phone"/> является телефонным номером в международном формате.
        /// </summary>
        /// <param name="phone">Строка для проверки</param>
        public static bool IsMatch([NotNull] string phone)
        {
            Contract.Requires(!string.IsNullOrEmpty(phone));

            var match = PhoneRegex.Match(phone);
            return match.Success && match.Groups.Count == 6 &&
                   match.Groups.OfType<Group>().Take(6).All(g => g.Success && !g.Value.IsNullOrWhiteSpace());
        }

        /// <summary>
        /// Возвращает признак того, что строка <paramref name="phone"/> является телефонным номером в международном формате без кода страны.
        /// </summary>
        /// <param name="phone">Строка для проверки</param>
        public static bool IsMatchNumberWithoutCountryCode([NotNull] string phone)
        {
            Contract.Requires(!string.IsNullOrEmpty(phone));

            var match = PhoneWithoutCountryCodeRegex.Match(phone);
            return match.Success && match.Groups.Count == 5 &&
                   match.Groups.OfType<Group>().Take(5).All(g => g.Success && !g.Value.IsNullOrWhiteSpace());
        }

        /// <summary>
        /// Приводит телефонный номер без кода страны к международному формату.
        /// </summary>
        [NotNull]
        private static string NormalizeNumberWithoutCountryCode([NotNull] string phone, [NotNull] string cultureName, [NotNull] string cafeSetupCountryCode)
        {
            Contract.Requires(IsMatchNumberWithoutCountryCode(phone));
            Contract.Requires(!string.IsNullOrEmpty(phone));
            Contract.Requires(!string.IsNullOrEmpty(cultureName));

            var normalizedCountryCode = GetNormalizedCountryCode(cafeSetupCountryCode, cultureName);
            var match = PhoneWithoutCountryCodeRegex.Match(phone);
            return normalizedCountryCode + match.Groups.Cast<Group>().Skip(1).Select(g => g.Value).Join("");
        }

        /// <summary>
        /// Возвращает признак того, что строка <paramref name="phone"/> является телефонным номером в международном или коротком формате.
        /// </summary>
        /// <param name="phone">Строка для проверки</param>
        public static bool IsMatchFullOrWithoutCountryCodeOrShortNumber([NotNull] string phone)
        {
            return IsMatch(phone) || IsMatchNumberWithoutCountryCode(phone) || IsMatchShortNumber(phone);
        }

        /// <summary>
        /// Приводит телефонный номер в коротком формате к международному формату.
        /// </summary>
        [NotNull]
        private static string NormalizeShortNumber([NotNull] string phone, [NotNull] string cultureName, [NotNull] string cityCode, [NotNull] string cafeSetupCountryCode)
        {
            Contract.Requires(IsMatchShortNumber(phone));
            Contract.Requires(!string.IsNullOrEmpty(phone));
            Contract.Requires(!string.IsNullOrEmpty(cultureName));
            Contract.Requires(!string.IsNullOrEmpty(cityCode));

            // если телефон начинается с подстроки = "телефонный код государства", код государства отрезается
            var normalizedCountryCode = GetNormalizedCountryCode(cafeSetupCountryCode, cultureName);
            var index = phone.IndexOf(normalizedCountryCode);
            phone = (index >= 0) ? phone.Remove(index, normalizedCountryCode.Length) : phone;

            var match = ShortPhoneRegex.Match(phone);
            return normalizedCountryCode + cityCode +
                match.Groups.Cast<Group>().Skip(2).Select(g => g.Value).Join("");
        }

        /// <summary>
        /// Возвращает признак того, что строка <paramref name="phone"/> является телефонным номером в коротком формате.
        /// </summary>
        /// <param name="phone">Строка для проверки</param>
        private static bool IsMatchShortNumber([NotNull] string phone)
        {
            Contract.Requires(!string.IsNullOrEmpty(phone));

            var match = ShortPhoneRegex.Match(phone);
            return match.Success;
        }

        private static bool IsRussianUser(string cultureName)
        {
            return
                string.Equals(cultureName, "ru",
                              StringComparison.CurrentCultureIgnoreCase) ||
                string.Equals(cultureName, "ru-Ru",
                              StringComparison.CurrentCultureIgnoreCase);
        }

        /// <summary>
        /// Пытается нормализовать код страны <paramref name="countryCode"/>.
        /// </summary>
        [CanBeNull]
        private static string GetNormalizedCountryCode([CanBeNull] string countryCode, string cultureName)
        {
            if (countryCode == "8" && IsRussianUser(cultureName))
            {
                return "+7";
            }
            else if (!string.IsNullOrEmpty(countryCode) && countryCode[0] != '+')
            {
                return string.Format("+{0}", countryCode);
            }
            else
            {
                return countryCode;
            }
        }
    }
}