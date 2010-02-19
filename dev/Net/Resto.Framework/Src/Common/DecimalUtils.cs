using System;
using System.Globalization;
using System.Linq;

namespace Resto.Framework.Common
{
    public static class DecimalUtils
    {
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

        public static decimal WeightRound(this decimal amount, int decimals)
        {
            return Math.Round(amount, decimals, MidpointRounding.AwayFromZero);
        }

        [Obsolete("Для распределения денежных сумм в зависимости от текущей валюты нужно использовать CurrencyHelper.CurrencySpecificDistributeUniformly")]
        public static Decimal[] DistributeUniformly(Decimal[] sums, Decimal expectedSum)
        {
            return DistributeUniformly(sums, expectedSum, 2);
        }

        public static Decimal[] DistributeUniformly(Decimal[] sums, Decimal expectedSum, int decimals)
        {
            if (sums.Length == 0)
            {
                return sums;
            }
            Decimal currentSum = Decimal.Zero;
            foreach (Decimal value in sums)
            {
                currentSum += value;
            }
            if (Decimal.Zero == currentSum)
            {
                return sums;
            }
            Decimal rate = expectedSum / currentSum;
            var result = new Decimal[sums.Length];
            Decimal initialPartialSum = Decimal.Zero;
            Decimal previousFixedPartialSum = Decimal.Zero;
            for (int i = 0; i < sums.Length - 1; i++)
            {
                initialPartialSum += sums[i];
                Decimal fixedPartialSum = Math.Round(initialPartialSum * rate, decimals);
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
            int powera = Math.Abs(power);
            decimal res = 1m;
            for (int i = 1; i <= powera; ++i)
                res *= value;
            return power == powera ? res : 1m / res;
        }

        public static decimal[] SplitWeight(this decimal value, int parts)
        {
            const decimal MIN_WEIGHT = 0.001m;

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
                var formatString = String.Format("{{0}}{{1:D{0}}}", fractPartLength);
                return String.Format(formatString, CultureInfo.CurrentUICulture.NumberFormat.NumberDecimalSeparator, fractAmount);
            }
            return String.Empty;
        }

        /// <summary>
        /// Проверяет, является представленное число целым
        /// </summary>
        public static bool IsIntegral(this decimal value)
        {
            return value - Math.Truncate(value) == 0;
        }
    }
}
