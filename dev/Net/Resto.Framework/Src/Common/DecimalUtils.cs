using System;
using System.Globalization;
using System.Linq;

namespace Resto.Framework.Common
{
    public static class DecimalUtils
    {
        private const decimal MinWeight = 0.001m;

        private static CultureInfo FormatCulture
        {
            get { return CultureInfo.CurrentCulture; }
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
            var rounded = WeightRound(amount);
            return rounded >= amount ? rounded : rounded + MinWeight;
        }

        public static decimal Pow(this decimal value, int power)
        {
            if (power == 0)
                return 1m;
            var absPower = Math.Abs(power);
            var res = 1m;
            for (var i = 1; i <= absPower; ++i)
                res *= value;
            return power == absPower ? res : 1m / res;
        }

        public static decimal[] SplitWeight(this decimal value, int parts)
        {
            if (parts < 1)
                throw new ArgumentOutOfRangeException("parts", parts, "Parts must be greater or equal than 1.");
            if (value < 0)
                throw new ArgumentOutOfRangeException("value", value, "Value must greater than zero.");
            if (value < MinWeight * parts)
                throw new ArgumentOutOfRangeException("value", value, "Value is too small.");


            var val = value.WeightRound();

            if (parts == 1)
                return new[] { val };

            var part = (val / parts).WeightRound();
            var rest = val - part * parts;
            var count = (int)Math.Abs(rest / MinWeight);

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
            return GetFormattedIntegerAmountPart(amount, NumberFormatInfo.CurrentInfo);
        }

        public static string GetFormattedIntegerAmountPart(decimal amount, IFormatProvider formatProvider)
        {
            var intAmount = (int)amount;
            return intAmount.ToString(formatProvider);
        }

        public static string GetFormattedFractionalAmountPart(decimal amount)
        {
            return GetFormattedFractionalAmountPart(amount, FormatCulture);
        }

        public static string GetFormattedFractionalAmountPart(decimal amount, CultureInfo culture)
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
                return string.Format(formatString, culture.NumberFormat.NumberDecimalSeparator, fractAmount);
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
        /// Пытается распарсить строку в decimal
        /// </summary>
        /// <param name="str">Строка, подвергаемая парсингу</param>
        /// <param name="result">Полученное число</param>
        /// <param name="useCurrencySeparator">
        /// Если true - при парсинге будет использован дробный разделитель валюты,
        /// иначе - дробный разделитель чисел
        /// </param>
        /// <returns>true если удалось распарсить, иначе false</returns>
        public static bool TryParseStr(string str, out decimal result, bool useCurrencySeparator = false)
        {
            result = 0m;
            if (str.IsNullOrEmpty())
            {
                return false;
            }

            var separator = useCurrencySeparator
                ? CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator
                : CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

            return decimal.TryParse(str.Replace(",", separator), out result) ||
                decimal.TryParse(str.Replace(".", separator), out result);
        }
    }
}
