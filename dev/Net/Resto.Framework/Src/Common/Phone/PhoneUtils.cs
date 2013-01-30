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

        public const string UncompletedPhoneRegexString =
            @"^(8|\+?\d{1,3})? ?\(?(\d{0,3})\)? ?(\d{0,3})[ -]?(\d{0,2})[ -]?(\d{0,2})$";
        private readonly static Regex PhoneRegex = new Regex(PhoneRegexString, RegexOptions.Compiled | RegexOptions.Singleline);

        private static readonly Regex UncompletedPhoneRegex = new Regex(UncompletedPhoneRegexString,
                                                                        RegexOptions.Compiled | RegexOptions.Singleline);

        [NotNull]
        public static string Normalize([NotNull] string phone, [NotNull] string cultureName)
        {
            Contract.Requires(IsMatch(phone));
            Contract.Requires(!string.IsNullOrEmpty(phone));
            Contract.Requires(!string.IsNullOrEmpty(cultureName));

            Match match = PhoneRegex.Match(phone);
            Group countryCode = match.Groups[1];
            return GetNormalizedCountryCode(countryCode.Value, cultureName) +
                   match.Groups.Cast<Group>().Where(g => g.Success).Skip(2).Select(g => g.Value).Join("");
        }

        [CanBeNull]
        public static string TryNormalize([NotNull] string phone, [NotNull] string cultureName)
        {
            Contract.Requires(!string.IsNullOrEmpty(phone));
            Contract.Requires(!string.IsNullOrEmpty(cultureName));

            Match match = UncompletedPhoneRegex.Match(phone);
            if (match.Success && match.Groups.Count > 1)
            {
                Group countryCode = match.Groups[1];
                return GetNormalizedCountryCode(countryCode.Value, cultureName) +
                       match.Groups.Cast<Group>().Where(g => g.Success).Skip(2).Select(g => g.Value).Join("");
            }
            else
            {
                return null;
            }
        }

        public static bool IsMatch([NotNull] string phone)
        {
            Contract.Requires(!string.IsNullOrEmpty(phone));

            Match match = PhoneRegex.Match(phone);
            return match.Success && match.Groups.Count == 6 &&
                   match.Groups.OfType<Group>().Take(6).All(g => g.Success && !g.Value.IsNullOrEmptyOrWhiteSpace());
        }

        private static bool IsRussianUser(string cultureName)
        {
            return
                string.Equals(cultureName, "ru",
                              StringComparison.CurrentCultureIgnoreCase) ||
                string.Equals(cultureName, "ru-Ru",
                              StringComparison.CurrentCultureIgnoreCase);
        }

        private static string GetNormalizedCountryCode(string countryCode, string cultureName)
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