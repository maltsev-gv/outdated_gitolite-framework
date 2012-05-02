using System;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using JetBrains.Annotations;

namespace Resto.Framework.Common.Helpers
{
    public class PhoneUtils
    {
        public const string PhoneRegexString =
            @"^(8|\+?\d{1,3})? ?\(?(\d{3})\)? ?(\d{3})[ -]?(\d{2})[ -]?(\d{2})$";
        private readonly static Regex PhoneRegex = new Regex(PhoneRegexString, RegexOptions.Compiled | RegexOptions.Singleline);

        public static string Normalize(string phone)
        {
            Contract.Requires(IsMatch(phone));

            Match match = PhoneRegex.Match(phone);
            Group countryCode = match.Groups.Cast<Group>().ElementAt(1);
            return GetNormalizedCountryCode(countryCode.Value) +
                   match.Groups.Cast<Group>().Where(g => g.Success).Skip(2).Select(g => g.Value).Join("");
        }

        public static bool IsMatch([NotNull] string phone)
        {
            Match match = PhoneRegex.Match(phone);
            return match.Success && match.Groups.Count == 6 &&
                   match.Groups.OfType<Group>().Take(6).All(g => g.Success && !g.Value.IsNullOrEmptyOrWhiteSpace());
        }

        private static bool IsRussianUser()
        {
            return
                string.Equals(Thread.CurrentThread.CurrentUICulture.Name, "ru",
                              StringComparison.CurrentCultureIgnoreCase) ||
                string.Equals(Thread.CurrentThread.CurrentUICulture.Name, "ru-Ru",
                              StringComparison.CurrentCultureIgnoreCase);
        }

        private static string GetNormalizedCountryCode(string countryCode)
        {
            if (countryCode == "8" && IsRussianUser())
            {
                return "+7";
            }
            else if (countryCode[0] != '+')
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