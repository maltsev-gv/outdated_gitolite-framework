using System;

namespace Resto.Framework.Common
{
    public class DecimalUtils
    {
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
    }
}