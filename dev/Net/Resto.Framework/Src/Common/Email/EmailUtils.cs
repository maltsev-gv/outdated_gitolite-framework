using System.Text.RegularExpressions;

namespace Resto.Framework.Src.Common.Email
{
    public class EmailUtils
    {
        private static readonly Regex EmailRegex = new Regex(@"[a-zA-Z0-9._%-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,4}",
                                                             RegexOptions.Compiled | RegexOptions.IgnoreCase);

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
