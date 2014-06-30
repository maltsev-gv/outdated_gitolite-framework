using System;
using System.Text.RegularExpressions;

namespace Resto.Framework.Common.Phone
{
    public static class SmsUtils
    {
        struct SmsPartThresholds
        {
            /// <summary>
            /// Максимальное число символов, которое может содержать сообщение из одной СМС
            /// </summary>
            public readonly int OneSmsLength;
            /// <summary>
            /// Максимальное число символов, которое может содержать сообщение из двух СМС 
            /// </summary>
            public readonly int TwoSmsLength;
            /// <summary>
            /// Максимальное число сммволов каждой последующей СМС для сообщения, размер которого больше сообщения из двух СМС.
            /// </summary>
            public readonly int FollowingPartLength;

            public SmsPartThresholds(int one, int two, int following)
            {
                OneSmsLength = one;
                TwoSmsLength = two;
                FollowingPartLength = following;
            }
        }
        /// <summary>
        /// Размеры порогов для смс сообщений в 7-битной кодировке
        /// </summary>
        private static readonly SmsPartThresholds Thresold7Bits = new SmsPartThresholds(160, 306, 153);
        /// <summary>
        /// Размеры порогов для смс сообщений в 16-битной кодировке
        /// </summary>
        private static readonly SmsPartThresholds Thresold16Bits = new SmsPartThresholds(70, 134, 67);
        
        private const string Sms7BitSymbols = @"^[0-9a-zA-Z\p{P}\s]+$";

        /// <summary>
        /// Эвристика, позволяющая более точно оценивать размер сообщения в единицах смс.
        /// Сообщения, удовлетворяющих данному выражению, точно будут закодированы в 7-битной кодировке.
        /// Но нельзя утверждать, что все 7-битные сообщения будут удовлетворять данному выражению (это касается немцев, французов)
        /// </summary>
        private readonly static Regex Sms7BitSymbolsRegex = new Regex(Sms7BitSymbols, RegexOptions.Compiled | RegexOptions.Multiline);

        private static int Estimate(SmsPartThresholds threshold, int length)
        {
            if (length <= threshold.OneSmsLength)
            {
                return 1;
            }
            if (length <= threshold.TwoSmsLength)
            {
                return 2;
            }
            return (int)(Math.Ceiling((decimal)(length - threshold.TwoSmsLength) / threshold.FollowingPartLength)) + 2;
        }

        /// <summary>
        /// Верхняя оценка длины сообщения требуемым для его отправки количеством СМС, учитывающая способ кодировки символов сообщения.
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static int GetSmsCountEstimation(string text)
        {
            if (Sms7BitSymbolsRegex.IsMatch(text))
                return Estimate(Thresold7Bits, text.Length);
            return Estimate(Thresold16Bits, text.Length);
        }

        /// <summary>
        /// Верхняя оценка длины сообщения требуемым для его отправки количеством СМС
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        public static int GetSmsCountEstimation(int length)
        {
            return Estimate(Thresold16Bits, length);
        }
    }
}
