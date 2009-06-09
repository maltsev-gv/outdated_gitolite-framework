using System;

namespace Resto.Framework.Common
{
    public static class DecimalUtils
    {
        /// <summary>
        /// Округлить денежную сумму до второго знака после запятой.
        /// </summary>
        /// <param name="sum">Сумма</param>
        /// <returns>Округленная сумма</returns>
        public static decimal MoneyRound(this decimal sum)
        {
            return Math.Round(sum, 2, MidpointRounding.AwayFromZero);
        }

        public static Decimal[] DistributeUniformly(Decimal[] sums, Decimal expectedSum)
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
                Decimal fixedPartialSum = Math.Round(initialPartialSum * rate, 2);
                result[i] = Math.Round(fixedPartialSum - previousFixedPartialSum, 2);
                previousFixedPartialSum = fixedPartialSum;
            }
            result[sums.Length - 1] = Math.Round(expectedSum - previousFixedPartialSum, 2);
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

        public static decimal[] Split(decimal amount, decimal multiplicand, decimal divisor)
        {
            var results = new decimal[2];
            results[0] = MoneyRound(amount * multiplicand / divisor);
            results[1] = amount - results[0];
            return results;
        }

        public static decimal Pow(this decimal value, int power)
        {
            if (power == 0)
                return 1m;
            int powera = Math.Abs(power);
            decimal res = 1m;
            for (int i = 1; i <= powera; ++i)
                res *= value;
            return power == powera ? res : 1m/res;
        }
    }
}