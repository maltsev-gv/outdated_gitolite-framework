using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using GemCard;

namespace Resto.Framework.POS
{
    /// <summary>
    /// Класс со вспомогательными extension-методами, используемыми в реализации
    /// класса <see cref="PCSCSmartCardReader"/>
    /// </summary>
    internal static class PCSCHelpers
    {
        /// <summary>
        /// Проверка, успешно ли выполнена APDU команда для получения данных
        /// </summary>
        public static bool GetDataOK(this APDUResponse response)
        {
            return response.Status == 0x9000; // SW1=90 SW2=00
        }

        /// <summary>
        /// Проверка, успешно ли выполнена APDU команда для получения длины данных
        /// </summary>
        public static bool GetLengthOK(this APDUResponse response)
        {
            return response.SW1 == 0x6C; // SW1=6C SW2=length
        }

        /// <summary>
        /// Получение длины данных из ответа на APDU команду для получения длины
        /// </summary>
        public static byte GetRecievedLength(this APDUResponse response)
        {
            return response.SW2; // SW2=length
        }
    }
}