using System.Text.RegularExpressions;

namespace Resto.Framework.Common.Email
{
    public class EmailUtils
    {
        public static readonly string EmailRegexMask = @"[a-zA-Z0-9._%-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,4}";
        private static readonly Regex EmailRegex = new Regex(EmailRegexMask, RegexOptions.Compiled | RegexOptions.IgnoreCase);

        // Метод для проверки правильности ввода e-mail
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return false;
            }
            return EmailRegex.IsMatch(email);
        }
    }
}
