using System.Collections.Generic;
using System.IO;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Вспомогательный класс для работы с файлами
    /// </summary>
    public static class FileHelper
    {
        private const char DEFAULT_REPLACE_CHAR = ' ';

        /// <summary>
        /// Заменить все недопустимые символы в имени файла на пробелы
        /// </summary>
        /// <param name="fileName">Исходное имя файла</param>
        /// <returns>Результирующее имя файла</returns>
        public static string NormalizeFileName(string fileName)
        {
            return NormalizeFileName(fileName, DEFAULT_REPLACE_CHAR);
        }

        /// <summary>
        /// Заменить все недопустимые символы в имени файла
        /// </summary>
        /// <param name="fileName">Исходное имя файла</param>
        /// <param name="replaceChar">Символ, который будет использоваться при замене</param>
        /// <returns>Результирующее имя файла</returns>
        public static string NormalizeFileName(string fileName, char replaceChar)
        {
            return NormalizeFileName(fileName, replaceChar, null);
        }

        /// <summary>
        /// Заменить все недопустимые символы в имени файла
        /// </summary>
        /// <param name="fileName">Исходное имя файла</param>
        /// <param name="replaceChar">Символ, который будет использоваться при замене</param>
        /// <param name="additionalInvalidChars">Дополнительные символы, использование которых в имени файлов запрещено</param>
        /// <returns>Результирующее имя файла</returns>
        public static string NormalizeFileName(string fileName, char replaceChar, char[] additionalInvalidChars)
        {
            List<char> invalidChars = new List<char>(Path.GetInvalidFileNameChars());
            if (additionalInvalidChars != null)
            {
                invalidChars.AddRange(additionalInvalidChars);
            }
            foreach (char badChar in invalidChars)
            {
                int ind = fileName.IndexOf(badChar);
                if (ind >= 0)
                    fileName = fileName.Replace(badChar, replaceChar);
            }
            return fileName;
        }
    }
}