using System;

namespace Resto.Framework.Src.Common.Helpers
{
    /// <summary>
    /// Вспомогательные методы для работы с текстом SMS
    /// </summary>
    public class SmsCountHelper
    {
        // стандартная длина СМС-сообщения 70 -> 134 -> 201 -> 268 ...
        private const int StandardFirstSmsLength = 70;
        private const int StandardSecondSmsLength = 64;
        private const int StandardFollowingSmsLength = 67;

        /// <summary>
        /// Возвращает количество частей SMS-сообщения по его длине
        /// </summary>
        /// <param name="smsLength">Длина SMS-сообщения</param>
        public static int GetSmsCount(int smsLength)
        {
            if (smsLength <= StandardFirstSmsLength)
            {
                return 1;
            }
            else if (smsLength <= StandardFirstSmsLength + StandardSecondSmsLength)
            {
                return 2;
            }
            else
            {
                return (int)(Math.Ceiling((decimal)(smsLength - StandardFirstSmsLength - StandardSecondSmsLength) / StandardFollowingSmsLength)) + 2;
            }
        }
    }
}