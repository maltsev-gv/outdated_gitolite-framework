using System;
using System.Text.RegularExpressions;

namespace Resto.Framework.Common.Phone
{
    public static class SmsUtils
    {
        private static int[] LongSmsLengths = { 160, 146, 153 };
        private static int[] ShortSmsLengths = { 70, 64, 67 };
        private const string LongLengthSymbols = @"^[0-9a-zA-Z\p{P}\s]+$";
        private static Regex LongLengthRegex = new Regex(LongLengthSymbols, RegexOptions.Compiled | RegexOptions.Multiline);
       
        private static int Estimate(int[] lengths, int length)
        {
            if (length <= lengths[0])
            {
                return 1;
            }
            if (length <= lengths[0] + lengths[1])
            {
                return 2;
            }
            return (int)(Math.Ceiling((decimal)(length - lengths[0] - lengths[1]) / lengths[2])) + 2;
        }

        public static int GetSmsCountEstimation(string text)
        {
            if (LongLengthRegex.IsMatch(text))
                return Estimate(LongSmsLengths, text.Length);
            return Estimate(ShortSmsLengths, text.Length);
        }

        public static int GetSmsCountEstimation(int length)
        {
            return Estimate(ShortSmsLengths, length);
        }
    }
}
