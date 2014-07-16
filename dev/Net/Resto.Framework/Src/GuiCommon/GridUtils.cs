using System.Text.RegularExpressions;

using DevExpress.XtraGrid;

// ReSharper disable CheckNamespace
namespace Resto.Framework.Common
// ReSharper restore CheckNamespace
{
    /// <summary>
    /// Класс-помошник работы с таблицами DevExpress <see cref="GridControl"/>
    /// </summary>
    /// <remarks>
    /// Не используется RestoGrid для отвязки от "тяжелого" Framework из подрепозитория
    /// </remarks>
    public static class GridUtils
    {
        /// <summary>
        /// Экранирование текста в фильтре DevExpress
        /// </summary>
        /// <remarks>
        /// Правила описаны: https://documentation.devexpress.com/#windowsforms/CustomDocument2567
        /// </remarks>
        public static string FormatToEscapeFilter(string text)
        {
            if (!text.IsNullOrEmpty())
            {
                text = text.Replace(@"'", @"''");
            }

            return text;
        }

        /// <summary>
        /// Экранирование текста в LIKE-тексте фильтра DevExpress
        /// </summary>
        /// <remarks>
        /// Правила описаны: https://documentation.devexpress.com/#windowsforms/CustomDocument2567
        /// </remarks>
        public static string FormatToLikeFilter(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            // Экранирование символов <'>
            text = FormatToEscapeFilter(text);

            // Обрамление символов '[', ']', '%', '_' квадратными кавычками
            return Regex.Replace(text, @"\[|\]|%|_+", delegate(Match match)
            {
                string v = match.ToString();
                return string.Format("[{0}]", v);
            });
        }
    }
}
