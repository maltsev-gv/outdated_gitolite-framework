using System;

namespace Resto.Framework.Common
{
    public static class LanguageUtils
    {
        /// <summary>
        /// Выбирает форму множественного числа слова в соответствии с количеством. 
        /// </summary>
        /// <param name="count">Количество (от 0 до <see cref="int.MaxValue"><c>Int32.MaxValue</c></see>).</param>
        /// <param name="wordWithEndFor1">
        /// Форма слова, используемая при <paramref name="count"/>,
        /// оканчивающимся на 1 (кроме чисел, оканчивающихся на 11).
        /// </param>
        /// <param name="wordWithEndFrom2To4">
        /// Форма слова, используемая при <paramref name="count"/>,
        /// оканчивающимся на 2, 3 или 4 (кроме чисел, оканчивающихся на 12, 13 или 14).
        /// </param>
        /// <param name="wordWithEndFrom5To0">
        /// Форма слова, используемая при <paramref name="count"/>,
        /// оканчивающимся на 0, 5, 6, 7, 8, 9 и оканчивающимся на 11, 12, 13 или 14.
        /// </param>
        /// <returns>
        /// Слово в нужной форме множественного числа
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="count"/><c> &lt; 0</c>.
        /// </exception>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="wordWithEndFor1"/><c> == null</c> или
        /// <paramref name="wordWithEndFrom2To4"/><c> == null</c> или
        /// <paramref name="wordWithEndFrom5To0"/><c> == null</c>.
        /// </exception>
        public static string SelectWordFormAccordingToCount(int count, string wordWithEndFor1, string wordWithEndFrom2To4, string wordWithEndFrom5To0)
        {
            if (count < 0)
                throw new ArgumentOutOfRangeException("count", count, "Count must be between 0 and Int32.MaxValue.");
            if (wordWithEndFor1 == null)
                throw new ArgumentNullException("wordWithEndFor1");
            if (wordWithEndFrom2To4 == null)
                throw new ArgumentNullException("wordWithEndFrom2To4");
            if (wordWithEndFrom5To0 == null)
                throw new ArgumentNullException("wordWithEndFrom5To0");

            var remain = count % 100;

            if (remain > 10 && remain < 15)
                return wordWithEndFrom5To0;

            remain %= 10;

            switch (remain)
            {
                case 1:
                    return wordWithEndFor1;
                case 2:
                case 3:
                case 4:
                    return wordWithEndFrom2To4;
                default:
                    return wordWithEndFrom5To0;
            }
        }
    }
}
