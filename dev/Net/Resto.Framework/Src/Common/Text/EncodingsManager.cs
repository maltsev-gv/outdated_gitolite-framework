using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JetBrains.Annotations;

namespace Resto.Framework.Text
{
    /// <summary>
    /// Вспомогательный класс для работы с различными кодировками включая 
    /// нестандартные (такими как армянская или китайская)
    /// </summary>
    public class EncodingsManager
    {
        private const string LeftToRightMark = "\u200E";
        private const byte QuestionMark = 0x3F;

        /// <summary>
        /// Коллекция нестандратных кодировок 
        /// </summary>
        private static IDictionary<string, Encoding> nonStdEncodingsMap = null;
        private static object lockNonStdEncodingsMap = new object();

        /// <summary>
        /// Коллекция признаков поддержки кодировкой сложных языков (чтение справа налево)
        /// </summary>
        private static IDictionary<string, bool> encodingComplexMap = null;
        private static object lockEncodingComplexMap = new object();

        /// <summary>
        /// Вернуть кодировку по текстовому имени
        /// </summary>
        /// <param name="codePageName">Название кодировки. см соответсвующую документацию по Encoding.GetEncoding</param>
        /// <returns>Ссылка на соответвующую кодировку или null если кодировка не поддерживается</returns>
        [CanBeNull]
        public static Encoding GetEncoding([NotNull] string codePageName)
        {
            if (String.IsNullOrEmpty(codePageName))
                throw new ArgumentException("Invalid code page name specified", "codePageName");

            Encoding resultEncoding = null;
            
            // Пробуем поискать в уже созданных кодировках
            if (!GetEncodingNonStd(codePageName, ref resultEncoding))
            {
                try
                {
                    // Если стандартная кодировка то возвращаем ее 
                    resultEncoding = Encoding.GetEncoding(codePageName);
                }
                catch (ArgumentException)
                {
                    lock (lockNonStdEncodingsMap)
                    {
                        // Пробуем поискать в уже созданных кодировках
                        if (!GetEncodingNonStd(codePageName, ref resultEncoding))
                        {
                            // Пробуем создать нестандартную кодировку 
                            if (String.Compare(codePageName, ArmSCII8Encoding.Name, true) == 0)
                            {
                                resultEncoding = new ArmSCII8Encoding();
                            }
                            else if (String.Compare(codePageName, VietnamEncoding.Name, true) == 0)
                            {
                                resultEncoding = new VietnamEncoding();
                            }
                            else if (String.Compare(codePageName, Arabic864Encoding.Name, true) == 0)
                            {
                                resultEncoding = new Arabic864Encoding();
                            }

                            // todo добавить тут другие нестандартные кодировки 
                            //else if (String.Compare(codePageName, ChineseEncoding.Name, true) == 0)
                            //{                    
                            //    // resultEncoding = new ChineseEncoding();  
                            //}

                            if (resultEncoding != null)
                            {
                                // Проверяем была ли создана карта нестандартных кодировок
                                if (nonStdEncodingsMap == null)
                                    nonStdEncodingsMap = new Dictionary<string, Encoding>();
                                // Регистрируем в карте
                                nonStdEncodingsMap.Add(codePageName, resultEncoding);
                            }
                        }
                    }

                }
            }
            if (resultEncoding != null)
            {
                lock (lockNonStdEncodingsMap)
                {
                    //Определить, поддерживаются ли кодировкой спец. символы
                    if (encodingComplexMap == null)
                        encodingComplexMap = new Dictionary<string, bool>();
                    if (!encodingComplexMap.ContainsKey(codePageName))
                        encodingComplexMap.Add(codePageName,
                                               resultEncoding.GetBytes(LeftToRightMark + "abc")[0] != QuestionMark);
                }
            }
            System.Diagnostics.Debug.Assert(resultEncoding != null);
            return resultEncoding;
        }

        /// <summary>
        /// Вернуть не стандратную кодировку по текстовому имени
        /// </summary>
        /// <param name="codePageName">Название кодировки. см соответсвующую документацию по Encoding.GetEncoding</param>
        /// <param name="encoding">Ссылка на соответвующую кодировку или null если кодировка не поддерживается</param>
        /// <returns>Есть ли уже созданная не стандартная кодировка</returns>
        private static bool GetEncodingNonStd([NotNull] string codePageName, ref Encoding encoding)
        {
            lock (lockNonStdEncodingsMap)
            {
                if (nonStdEncodingsMap != null &&
                    nonStdEncodingsMap.TryGetValue(codePageName, out encoding))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Вернуть кодировку по имени и если кодировка не найдена вернуть кодировку предложенную по умолчанию 
        /// </summary>
        /// <param name="codePageName">Название кодировки</param>
        /// <param name="defaultEncoding">Кодировка по умолчанию. Может быть null</param>
        /// <returns>Найденную кодировку или кодировуку по умолчанию</returns>
        public static Encoding GetEncoding(string codePageName, Encoding defaultEncoding)
        {
            if (String.IsNullOrEmpty(codePageName))
                return defaultEncoding;
            return GetEncoding(codePageName) ?? defaultEncoding;
        }

        /// <summary>
        /// Поддерживаются ли символы leftToRightMark для форматирования текста в указанной кодировке, при необходимости содается кодировка по указанному имени
        /// </summary>
        /// <param name="codePageName">Название кодировки</param>
        /// <returns>Поддерживается ли символ leftToRightMark или false если кодировка не найдена</returns>
        public static bool IsRightToLeftSupported(string codePageName)
        {
            var isSupported = false;
            if (String.IsNullOrEmpty(codePageName))
                return isSupported;
            lock (lockEncodingComplexMap)
            {
                if (encodingComplexMap == null || !encodingComplexMap.ContainsKey(codePageName))
                    GetEncoding(codePageName); //создадим кодировку

                if (encodingComplexMap != null &&
                    encodingComplexMap.TryGetValue(codePageName, out isSupported))
                    return isSupported;
            }
            return isSupported;
        }
    }
}
