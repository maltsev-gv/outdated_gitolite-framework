using System.Text.RegularExpressions;

namespace Resto.Framework.Src.Common.Email
{
    public class EmailUtils
    {
        public const string EmailRegex = @"[a-zA-Z0-9._%-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,4}";

        // Метод для проверки правльности ввода e-mail
        public static bool IsRightEmailFormat(string email)
        {
            if (email == null)
            {
                return false;
            }
            Match isMatch = Regex.Match(email, EmailRegex, RegexOptions.IgnoreCase);
            return isMatch.Success;
        }
    }
}
