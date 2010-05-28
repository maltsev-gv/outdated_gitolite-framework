using System;
using System.Globalization;
using System.Linq;

namespace Resto.Framework.Common
{
    public static class DecimalUtils
    {
        private const decimal MIN_WEIGHT = 0.001m;

        private static CultureInfo FormatCulture
        {
            get { return CultureInfo.CurrentCulture; }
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
        /// Округлить денежную сумму до количества знаков после запятой равному параметру decimals.
        /// </summary>
        /// <param name="sum">Сумма</param>
        /// <param name="decimals">Число знаков после запятой</param>
        /// <returns>Округленная сумма</returns>
        public static decimal MoneyRound(this decimal sum, int decimals)
        {
            return Math.Round(sum, decimals, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// Округлить вес до третьего знака после запятой.
        /// </summary>
        /// <param name="amount">Вес</param>
        /// <returns>Округленный вес</returns>
        public static decimal WeightRound(this decimal amount)
        {
            return WeightRound(amount, 3);
        }

        /// <summary>
        /// Округлить вес до количества знаков после запятой, равному параметру decimals.
        /// </summary>
        /// <param name="amount">Вес</param>
        /// <param name="decimals">Число знаков после запятой</param>
        /// <returns>Округленный вес</returns>
        public static decimal WeightRound(this decimal amount, int decimals)
        {
            return Math.Round(amount, decimals, MidpointRounding.AwayFromZero);
        }

        public static decimal WeightCeiling(this decimal amount)
        {
            decimal rounded = WeightRound(amount);
            return rounded >= amount ? rounded : rounded + MIN_WEIGHT;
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
                var fixedPartialSum = Math.Round(initialPartialSum * rate, decimals);
                result[i] = Math.Round(fixedPartialSum - previousFixedPartialSum, decimals);
                previousFixedPartialSum = fixedPartialSum;
            }
            result[sums.Length - 1] = Math.Round(expectedSum - previousFixedPartialSum, decimals);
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

        public static decimal Pow(this decimal value, int power)
        {
            if (power == 0)
                return 1m;
            var absPower = Math.Abs(power);
            var res = 1m;
            for (int i = 1; i <= absPower; ++i)
                res *= value;
            return power == absPower ? res : 1m / res;
        }

        public static decimal[] SplitWeight(this decimal value, int parts)
        {
            if (parts < 1)
                throw new ArgumentOutOfRangeException("parts", parts, "Parts must be greater or equal than 1.");
            if (value < 0)
                throw new ArgumentOutOfRangeException("value", value, "Value must greater than zero.");
            if (value < MIN_WEIGHT * parts)
                throw new ArgumentOutOfRangeException("value", value, "Value is too small.");


            var val = value.WeightRound();

            if (parts == 1)
                return new[] { val };

            var part = (val / parts).WeightRound();
            var rest = val - part * parts;
            var count = (int)Math.Abs(rest / MIN_WEIGHT);

            var result = Enumerable.Repeat(part, parts - count);
            if (count > 0)
                result = result.Concat(Enumerable.Repeat(part + rest / count, count));

            return result.ToArray();
        }

        //Временный фикс для Петролеума
        public static decimal[] Split(decimal amount, decimal multiplicand, decimal divisor)
        {
            return SplitWeight(amount, multiplicand, divisor);
        }

        public static decimal[] SplitWeight(decimal amount, decimal multiplicand, decimal divisor)
        {
            var results = new decimal[2];
            results[0] = WeightRound(amount * multiplicand / divisor);
            results[1] = amount - results[0];
            return results;
        }

        public static string GetFormattedIntegerAmountPart(decimal amount)
        {
            var intAmount = (int)amount;
            return intAmount.ToString();
        }

        public static string GetFormattedFractionalAmountPart(decimal amount)
        {
            amount = amount.WeightRound();
            var fract = amount - Math.Floor(amount);
            if (fract > 0)
            {
                var fractPartLength = 0;
                while (fract != Math.Floor(fract))
                {
                    fract *= 10;
                    fractPartLength++;
                }
                var fractAmount = (int)fract;

                // Создаем format-строку вида {0}{1:Dn}, где n - длина дробной части
                var formatString = string.Format("{{0}}{{1:D{0}}}", fractPartLength);
                return string.Format(formatString, FormatCulture.NumberFormat.NumberDecimalSeparator, fractAmount);
            }
            return string.Empty;
        }

        /// <summary>
        /// Проверяет, является представленное число целым
        /// </summary>
        public static bool IsIntegral(this decimal value)
        {
            return value - Math.Truncate(value) == 0;
        }

        /// <summary>
        /// Преобразует денежную величину <paramref name="value"/> в строку
        /// с точностью <paramref name="fractionalPartLength"/> цифр в дробной части.
        /// Преобразование выполняется с использованием региональных настроек ОС для денежных величин.
        /// </summary>
        /// <param name="value">Денежная величина, котороую нужно преобразовать в строку</param>
        /// <param name="fractionalPartLength">Точность — количество цифр в дробной части строкового представления</param>
        /// <returns>
        /// Строковое представление денежной величины <paramref name="value"/>
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="fractionalPartLength"/><c> &lt; 0</c>
        /// </exception>
        public static string MoneyToString(this decimal value, int fractionalPartLength)
        {
            if (fractionalPartLength < 0)
                throw new ArgumentOutOfRangeException("fractionalPartLength", fractionalPartLength, "Fractional part length must be nonnegative");

            return value.MoneyRound(fractionalPartLength).ToString("n" + fractionalPartLength, FormatCulture);
        }

        /// <summary>
        /// Преобразует денежную величину <paramref name="value"/> в строку
        /// с точностью <paramref name="fractionalPartLength"/> цифр в дробной части и
        /// использованием символа валюты <paramref name="currencyString"/>.
        /// </summary>
        /// <param name="value">Денежная величина, котороую нужно преобразовать в строку</param>
        /// <param name="fractionalPartLength">Точность — количество цифр в дробной части строкового представления</param>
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
        /// <paramref name="fractionalPartLength"/><c> &lt; 0</c> или<br/>
        /// <paramref name="currencyString"/><c>.Trim().Length == 0</c>
        /// </exception>
        public static string MoneyToString(this decimal value, int fractionalPartLength, string currencyString, bool currencyStringAfterSum)
        {
            if (fractionalPartLength < 0)
                throw new ArgumentOutOfRangeException("fractionalPartLength", fractionalPartLength, "Fractional part length must be nonnegative");
            if (currencyString == null)
                throw new ArgumentNullException("currencyString");
            if (currencyString.Trim().Length == 0)
                throw new ArgumentOutOfRangeException("currencyString", currencyString, "Currency string must be nonempty");

            var formatString = currencyStringAfterSum
                ? "{0:n" + fractionalPartLength + "}\u00A0{1}"
                : "{1}\u00A0{0:n" + fractionalPartLength + "}";

            return string.Format(FormatCulture, formatString, value.MoneyRound(fractionalPartLength), currencyString.Trim());

            // \u00A0 — неразрывный пробел
        }

        /// <summary>
        /// Преобразует денежную величину <paramref name="value"/> в строку для печати (без разделителей групп символов)
        /// с точностью <paramref name="fractionalPartLength"/> цифр в дробной части.
        /// Преобразование выполняется с использованием региональных настроек ОС для денежных величин.
        /// </summary>
        /// <param name="value">Денежная величина, котороую нужно преобразовать в строку</param>
        /// <param name="fractionalPartLength">Точность — количество цифр в дробной части строкового представления</param>
        /// <returns>
        /// Строковое представление денежной величины <paramref name="value"/> для печати (без разделителей групп символов)
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="fractionalPartLength"/><c> &lt; 0</c>
        /// </exception>
        public static string MoneyToStringForPrint(this decimal value, int fractionalPartLength)
        {
            if (fractionalPartLength < 0)
                throw new ArgumentOutOfRangeException("fractionalPartLength", fractionalPartLength, "Fractional part length must be nonnegative");

            return value.MoneyRound(fractionalPartLength).ToString("f" + fractionalPartLength, FormatCulture);
        }
    }
}
