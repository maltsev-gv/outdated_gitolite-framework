using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resto.Framework.Text
{
    /// <summary>
    /// Вспомогательный класс для работы с различными кодировками включая 
    /// нестандартные (такими как армянская или китайская)
    /// </summary>
    public class EncodingsManager
    {
        /// <summary>
        /// Коллекция нестандратных кодировок 
        /// </summary>
        private static IDictionary<string, Encoding> _nonStdEncodingsMap = null;
        private static object _lock = new object();

        /// <summary>
        /// Вернуть кодировку по текстовому имени
        /// </summary>
        /// <param name="codePage">Название кодировки. см соответсвующую документацию по Encoding.GetEncoding</param>
        /// <returns>Ссылка на соответвующую кодировку или null если кодировка не поддерживается</returns>
        public static Encoding GetEncoding(string codePage)
        {
            if (String.IsNullOrEmpty(codePage))
                throw new ArgumentException("codePage", "Invalid code page name specified");

            Encoding resultEncoding = null;
            try
            {
                // Если стандартная кодировка то возвращаем ее 
                resultEncoding = Encoding.GetEncoding(codePage);
            }
            catch (ArgumentException)
            {
                // Пробуем поискать в уже созданных кодировках
                lock (_lock)
                {
                    if (_nonStdEncodingsMap != null &&
                        _nonStdEncodingsMap.TryGetValue(codePage, out resultEncoding) == true)
                        return resultEncoding;
                }

                // Пробуем создать нестандартную кодировку 
                if (String.Compare(codePage, "armscii-8", true) == 0)
                {
                    resultEncoding = new ArmSCII8Encoding();
                }
                else if (String.Compare(codePage, "vietnam", true) == 0)
                {
                    resultEncoding = new VietnamEncoding();
                }
                else if (String.Compare(codePage, "arabic864", true) == 0)
                {
                    resultEncoding = new Arabic864Encoding();
                }

                // todo добавить тут другие нестандартные кодировки 
                //else if (String.Compare(codePage, "chinese", true) == 0)
                //{                    
                //    // resultEncoding = new ChineseEncoding();  
                //}

                if (resultEncoding != null)
                {
                    // Проверяем была ли создана карта нестандартных кодировок
                    lock (_lock)
                    {
                        if (_nonStdEncodingsMap == null)
                            _nonStdEncodingsMap = new Dictionary<string, Encoding>();
                        // Регистрируем в карте
                        _nonStdEncodingsMap.Add(codePage, resultEncoding);
                    }
                }
            }
            catch(Exception)
            {
                // вернем null без исключений
            }
            System.Diagnostics.Debug.Assert(resultEncoding != null);
            return resultEncoding;
        }

        /// <summary>
        /// Вернуть кодировку по имени и если кодировка не найдена вернуть кодировку предложенную по умолчанию 
        /// </summary>
        /// <param name="codePage">Название кодировки</param>
        /// <param name="defaultEncoding">Кодировка по умолчанию. Может быть null</param>
        /// <returns>Найденную кодировку или кодировуку по умолчанию</returns>
        public static Encoding GetEncoding(string codePage,Encoding defaultEncoding)
        {
            if (String.IsNullOrEmpty(codePage))
                return defaultEncoding;
            Encoding resultEncoding = EncodingsManager.GetEncoding(codePage);
            return resultEncoding != null ? resultEncoding : defaultEncoding;
        }
    }
}
