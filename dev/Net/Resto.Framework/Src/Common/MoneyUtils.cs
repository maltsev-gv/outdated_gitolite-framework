using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;

namespace Resto.Framework.Common
{
    public static class MoneyUtils
    {
        private const int MinDecimals = -28;

        private static CultureInfo FormatCulture
        {
            get { return CultureInfo.CurrentUICulture; }
        }

        /// <summary>
        /// Округлить денежную сумму до второго знака после запятой.
        /// </summary>
        /// <param name="sum">Сумма</param>
        /// <returns>Округленная сумма</returns>
        [Obsolete("Для округления денежных сумм в зависимости от текущей валюты нужно использовать CurrencyHelper.CurrencySpecificMoneyRound")]
        public static decimal MoneyRound(this decimal sum)
        {
            return Math.Round(sum, 2, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// Округлить денежную сумму с точностью <paramref name="decimals"/>.
        /// </summary>
        /// <param name="sum">Сумма</param>
        /// <param name="decimals">
        /// Точность округления. Положительное значение — число знаков после запятой, отрицательное — число знаков до запятой.
        /// </param>
        /// <returns>Округленная сумма</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="decimals"/> меньше -28 или больше 28
        /// </exception>
        public static decimal MoneyRound(this decimal sum, int decimals)
        {
            return decimals >= 0 ? Math.Round(sum, decimals, MidpointRounding.AwayFromZero) : Round(sum, decimals);
        }

        private static decimal Round(decimal value, int decimals)
        {
            Debug.Assert(decimals < 0);

            if (decimals < MinDecimals)
                throw new ArgumentOutOfRangeException("decimals", decimals, "decimals too small");

            value = Math.Round(value, MidpointRounding.AwayFromZero);

            var modulus = (decimal)Math.Pow(10, -decimals);

            var remainder = value % modulus;

            if ((modulus / 2m) > remainder)
                return value - remainder;

            return value - remainder + modulus;
        }

        [Obsolete("Для распределения денежных сумм в зависимости от текущей валюты нужно использовать CurrencyHelper.CurrencySpecificDistributeUniformly")]
        public static Decimal[] DistributeUniformly(Decimal[] sums, Decimal expectedSum)
        {
            return DistributeUniformly(sums, expectedSum, 2);
        }

        public static Decimal[] DistributeUniformly(Decimal[] sums, Decimal expectedSum, int decimals)
        {
            if (sums.Length == 0)
                return sums;

            var currentSum = sums.Sum();
            if (currentSum == Decimal.Zero)
                return sums;

            var rate = expectedSum / currentSum;
            var result = new Decimal[sums.Length];
            var initialPartialSum = Decimal.Zero;
            var previousFixedPartialSum = Decimal.Zero;
            for (int i = 0; i < sums.Length - 1; i++)
            {
                initialPartialSum += sums[i];
                var fixedPartialSum = MoneyRound(initialPartialSum * rate, decimals);
                result[i] = MoneyRound(fixedPartialSum - previousFixedPartialSum, decimals);
                previousFixedPartialSum = fixedPartialSum;
            }
            result[sums.Length - 1] = MoneyRound(expectedSum - previousFixedPartialSum, decimals);
            return result;
        }

        /// <summary>
        /// Вычисление процента <paramref name="percent"/> от суммы <paramref name="sum"/>
        /// </summary>
        /// 
        /// <param name="sum">
        /// Сумма, процент которой вычисляется
        /// </param>
        /// <param name="percent">
        /// Процент, который вычисляется от суммы
        /// </param>
        /// 
        /// <returns>
        /// Возвращает процент от суммы
        /// </returns>
        /// 
        /// <remarks>
        /// Получившаяся сумма не округляется!
        /// </remarks>
        public static decimal GetPercentOfSum(this decimal sum, decimal percent)
        {
            return sum * percent / 100.0m;
        }

        /// <summary>
        /// Преобразует денежную величину <paramref name="value"/> в строку
        /// с точностью <paramref name="decimals"/>.
        /// Преобразование выполняется с использованием региональных настроек ОС для денежных величин.
        /// </summary>
        /// <param name="value">Денежная величина, которую нужно преобразовать в строку</param>
        /// <param name="decimals">Точность округления. Положительное значение — число знаков после запятой, отрицательное — число знаков до запятой.</param>
        /// <returns>
        /// Строковое представление денежной величины <paramref name="value"/>
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="decimals"/> меньше -28 или больше 28
        /// </exception>
        public static string MoneyToString(this decimal value, int decimals)
        {
            return value.MoneyRound(decimals).ToString("n" + Math.Max(decimals, 0), FormatCulture);
        }

        /// <summary>
        /// Преобразует денежную величину <paramref name="value"/> в строку
        /// с точностью <paramref name="decimals"/> и
        /// использованием символа валюты <paramref name="currencyString"/>.
        /// </summary>
        /// <param name="value">Денежная величина, котороую нужно преобразовать в строку</param>
        /// <param name="decimals">Точность округления. Положительное значение — число знаков после запятой, отрицательное — число знаков до запятой.</param>
        /// <param name="currencyString">Символьное обозначение валюты, непустая строка</param>
        /// <param name="currencyStringAfterSum">
        /// Где выводить символьное обозначение валюты <paramref name="currencyString"/>:
        /// <c>true</c> — после суммы (например, рубли), <c>false</c> — до суммы (например, доллары США).
        /// </param>
        /// <returns>
        /// Строковое представление денежной величины <paramref name="value"/>
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="currencyString"/><c> == null</c>
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="currencyString"/><c>.Trim().Length == 0</c> или <paramref name="decimals"/> меньше -28 или больше 28
        /// </exception>
        public static string MoneyToString(this decimal value, int decimals, string currencyString, bool currencyStringAfterSum)
        {
            if (currencyString == null)
                throw new ArgumentNullException("currencyString");
            if (currencyString.Trim().Length == 0)
                throw new ArgumentOutOfRangeException("currencyString", currencyString, "Currency string must be nonempty");

            var formatString = currencyStringAfterSum
                                   ? "{0:n" + Math.Max(decimals, 0) + "}\u00A0{1}"
                                   : "{1}\u00A0{0:n" + Math.Max(decimals, 0) + "}";

            return String.Format(FormatCulture, formatString, value.MoneyRound(decimals), currencyString.Trim());

            // \u00A0 — неразрывный пробел
        }

        /// <summary>
        /// Преобразует денежную величину <paramref name="value"/> в строку для печати (без разделителей групп символов)
        /// с точностью <paramref name="decimals"/>.
        /// Преобразование выполняется с использованием региональных настроек ОС для денежных величин.
        /// </summary>
        /// <param name="value">Денежная величина, котороую нужно преобразовать в строку</param>
        /// <param name="decimals">Точность округления. Положительное значение — число знаков после запятой, отрицательное — число знаков до запятой.</param>
        /// <returns>
        /// Строковое представление денежной величины <paramref name="value"/> для печати (без разделителей групп символов)
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="decimals"/> меньше -28 или больше 28
        /// </exception>
        public static string MoneyToStringForPrint(this decimal value, int decimals)
        {
            return value.MoneyRound(decimals).ToString("n" + Math.Max(decimals, 0), FormatCulture);
        }
    }
}