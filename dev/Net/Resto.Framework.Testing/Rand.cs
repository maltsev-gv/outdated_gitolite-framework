using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Linq;
using JetBrains.Annotations;

namespace Resto.Framework.Testing
{
    public static class Rand
    {
        private static readonly StringBuilder RandomStringBuilder = new StringBuilder();
        private static readonly Random RandomNumbers = new Random();

        private static readonly StringBuilder Log = new StringBuilder();

        internal static string GetLog()
        {
            var logResult = Log.ToString();
            Log.Length = 0;
            return logResult;
        }

        internal static void ClearLog()
        {
            Log.Length = 0;
        }

        private static T WriteLog<T>(string message, T value)
        {
            if (Log.Length == 0)
                Log.AppendFormat("Randomizer log:").AppendLine();
            Log.AppendFormat("    {0}{1}", message, value).AppendLine();
            return value;
        }

        [Pure]
        public static bool GetRandomBool()
        {
            return WriteLog("Random bool: ", GetRandomBoolInternal());
        }

        [Pure]
        public static int GetRandomSignum()
        {
            return WriteLog("Random signum: ", GetRandomBoolInternal() ? 1 : -1);
        }

        [Pure]
        public static char GetRandomChar()
        {
            return WriteLog("Random char: ", GetRandomCharInternal());
        }

        [Pure]
        public static char GetRandomChar(int minValue, int maxValue)
        {
            return WriteLog("Random char: ", GetRandomCharInternal(minValue, maxValue));
        }

        [Pure]
        public static decimal GetRandomDecimal(int maxIntSize, int maxFractSize)
        {
            return WriteLog("Random decimal: ", (decimal)GetRandomDoubleInternal(maxIntSize, maxFractSize));
        }

        [Pure]
        public static decimal GetRandomPrice()
        {
            return WriteLog("Random price: ", (decimal)GetRandomDoubleInternal(5, 2));
        }

        [Pure]
        public static decimal GetRandomAmount()
        {
            return WriteLog("Random amount: ", Math.Max((decimal)GetRandomDoubleInternal(3, 3), 0.001m));
        }

        [Pure]
        public static double GetRandomDouble(int maxIntSize, int maxFractSize)
        {
            return WriteLog("Random double: ", GetRandomDoubleInternal(maxIntSize, maxFractSize));
        }

        [Pure]
        public static int GetRandomInt32()
        {
            return WriteLog("Random int: ", GetRandomInt32Internal(Int32.MinValue, Int32.MaxValue));
        }

        [Pure]
        public static int GetRandomInt32(int minValue, int maxValue)
        {
            return WriteLog("Random int: ", GetRandomInt32Internal(minValue, maxValue));
        }

        [Pure]
        public static long GetRandomInt64()
        {
            var bytes = new byte[8];
            RandomNumbers.NextBytes(bytes);
            return BitConverter.ToInt64(bytes, 0);
        }

        [Pure]
        public static TimeSpan GetRandomTimeSpan()
        {
            return TimeSpan.FromTicks(GetRandomInt64());
        }

        private static TimeSpan maxOffset = DateTime.MaxValue - DateTime.MinValue;

        [Pure]
        public static DateTime GetRandomDateTime()
        {
            return WriteLog("Random date: ", new DateTime(DateTime.MinValue.Ticks + GetRandomInt32(0, Math.Abs((int)maxOffset.Ticks))));
        }

        [Pure]
        public static DateTime GetRandomDateTime(DateTime minValue)
        {
            return GetRandomDateTime(minValue, DateTime.MaxValue);
        }

        [Pure]
        public static DateTime GetRandomDateTime(DateTime minValue, DateTime maxValue)
        {
            if (minValue > maxValue)
                throw new ArgumentException("Min value cannot be greater than max value.");

            return WriteLog("Random date: ", new DateTime(minValue.Ticks + GetRandomInt32(0, Math.Abs((int)(maxValue.Ticks - minValue.Ticks)))));
        }

        [Pure]
        public static string GetRandomString(int length)
        {
            RandomStringBuilder.Remove(0, RandomStringBuilder.Length);
            for (var i = 0; i < length; i++)
            {
                RandomStringBuilder.Append(GetRandomCharInternal());
            }
            return WriteLog("Random string: ", RandomStringBuilder.ToString());
        }

        [Pure]
        public static string GetRandomStringWithoutSpaces(int length)
        {
            RandomStringBuilder.Remove(0, RandomStringBuilder.Length);
            for (var i = 0; i < length; i++)
            {
                var c = GetRandomCharInternal();
                while (char.GetUnicodeCategory(c) == UnicodeCategory.SpaceSeparator)
                    c++;
                RandomStringBuilder.Append(c);
            }
            return WriteLog("Random string: ", RandomStringBuilder.ToString());
        }

        [Pure]
        public static string GetRandomStringLatin1(int length)
        {
            const int minValueUpper = (int)'A';
            const int maxValueUpper = (int)'Z';
            const int minValueLower = (int)'a';
            const int maxValueLower = (int)'z';

            RandomStringBuilder.Remove(0, RandomStringBuilder.Length);

            for (var i = 0; i < length; i++)
            {
                RandomStringBuilder.Append(GetRandomBoolInternal()
                    ? GetRandomCharInternal(minValueUpper, maxValueUpper)
                    : GetRandomCharInternal(minValueLower, maxValueLower));
            }
            return WriteLog("Random Latin1 string: ", RandomStringBuilder.ToString());
        }

        [Pure]
        public static string GetRandomStringLatin1(int minLength, int maxLength)
        {
            if (minLength < 0)
                throw new ArgumentOutOfRangeException("minLength", minLength, "minLength should be greater than or equal to zero");

            if (minLength > maxLength)
                throw new ArgumentOutOfRangeException("minLength", minLength, "minLength should be less than or equal to maxLength");

            var length = GetRandomInt32(minLength, maxLength + 1);
            return GetRandomStringLatin1(length);
        }

        [Pure]
        public static string GetRandomStringNumber(int length)
        {
            RandomStringBuilder.Length = 0;

            for (var i = 0; i < length; i++)
            {
                RandomStringBuilder.Append(GetRandomCharInternal('0', '9'));
            }
            return WriteLog("Random Latin1 alphanumeric string: ", RandomStringBuilder.ToString());
        }

        [Pure]
        public static string GetRandomStringLatin1AlphaNum(int length)
        {
            // ReSharper disable CharImplicitlyConvertedToNumeric
            var minMaxValues = new[] {
                new int[] {'A', 'Z' },
                new int[] {'a', 'z' },
                new int[] {'0', '9' }
            };
            // ReSharper restore CharImplicitlyConvertedToNumeric

            RandomStringBuilder.Remove(0, RandomStringBuilder.Length);

            for (var i = 0; i < length; i++)
            {
                var charType = GetRandomInt32Internal(0, 3);
                RandomStringBuilder.Append(GetRandomCharInternal(minMaxValues[charType][0], minMaxValues[charType][1]));
            }
            return WriteLog("Random Latin1 alphanumeric string: ", RandomStringBuilder.ToString());
        }


        [Pure]
        private static double GetRandomDoubleInternal(int maxIntSize, int maxFractSize)
        {
            var intSize = GetRandomInt32Internal(0, maxIntSize + 1);
            var fractSize = GetRandomInt32Internal(0, maxFractSize + 1);
            var intPart = GetRandomInt32Internal(0, (int)Math.Pow(10, intSize));
            var fractPart = GetRandomInt32Internal(0, (int)Math.Pow(10, fractSize));

            return fractPart * Math.Pow(0.1, fractSize) + intPart;
        }

        [Pure]
        private static bool GetRandomBoolInternal()
        {
            return GetRandomInt32Internal(0, 2) == 1;
        }

        [Pure]
        private static char GetRandomCharInternal()
        {
            return (char)GetRandomInt32Internal(0x0000, 0xFFFF);
        }

        [Pure]
        private static char GetRandomCharInternal(int minValue, int maxValue)
        {
            return (char)GetRandomInt32Internal(minValue, maxValue);
        }

        [Pure]
        private static int GetRandomInt32Internal(int minValue, int maxValue)
        {
            return RandomNumbers.Next(minValue, maxValue);
        }

        [Pure]
        public static T GetRandomObject<T>(params T[] objects)
        {
            return objects.GetRandom();
        }

        [Pure]
        public static T GetRandom<T>([NotNull] this IEnumerable<T> objects)
        {
            return objects.ToList().GetRandom();
        }

        [Pure]
        public static T GetRandom<T>([NotNull] this IList<T> objects)
        {
            return objects[GetRandomInt32(0, objects.Count - 1)];
        }

        [Pure]
        [NotNull]
        public static ICollection<T> GetRandomObjects<T>([NotNull] ICollection<T> objects)
        {
            if (objects == null)
                throw new ArgumentNullException("objects");

            return Shuffle(objects.Where(_ => GetRandomBool()));
        }

        [Pure]
        [NotNull]
        public static ICollection<T> GetRandomObjects<T>([NotNull] ICollection<T> objects, int minCount)
        {
            if (objects == null)
                throw new ArgumentNullException("objects");

            return GetRandomObjects(objects, minCount, objects.Count);
        }

        [Pure]
        [NotNull]
        public static ICollection<T> GetRandomObjects<T>([NotNull] ICollection<T> objects, int minCount, int maxCount)
        {
            if (objects == null)
                throw new ArgumentNullException("objects");
            if (minCount < 0)
                throw new ArgumentOutOfRangeException("minCount", minCount, "Minimum count must be non-negative");
            if (minCount > objects.Count)
                throw new ArgumentException("source objects count is less than minCount", "minCount");
            if (maxCount > objects.Count)
                throw new ArgumentException("source objects count is less than maxCount", "maxCount");
            if (minCount > maxCount)
                throw new ArgumentException(string.Format("minCount is greater than maxCount ({0} > {1})", minCount, maxCount));

            var randomIndices = Enumerable.Range(0, maxCount - minCount)
                .Select(_ => GetRandomBool())
                .Concat(Enumerable.Repeat(true, minCount))
                .Concat(Enumerable.Repeat(false, objects.Count - maxCount));
            var shuffledIndices = Shuffle(randomIndices);
            return Shuffle(objects.Where((_, i) => shuffledIndices[i]));
        }

        /// <summary>
        /// Перемешивает элементы на месте.
        /// </summary>        
        public static void ShuffleInPlace<T>([NotNull] IList<T> items)
        {
            var n = items.Count;
            while (n > 1)
            {
                var k = RandomNumbers.Next(n);
                n--;
                var temp = items[n];
                items[n] = items[k];
                items[k] = temp;
            }
        }

        /// <summary>
        /// Возвращает исходные элементы в перемешанном виде.
        /// </summary>        
        [NotNull]
        [Pure]
        public static IList<T> Shuffle<T>([NotNull] IEnumerable<T> items)
        {
            var result = new List<T>(items);
            ShuffleInPlace(result);
            return result;
        }

        /// <summary>
        /// Выполнить указанное действие несколько (1..10) раз.
        /// </summary>
        /// <param name="action"></param>
        public static void ExecuteSeveralTimes([NotNull, InstantHandle] Action action)
        {
            ExecuteSeveralTimes(action, 1, 10);
        }

        /// <summary>
        /// Выполнить указанное действие несколько (<paramref name="minTimes"/>..<paramref name="maxTimes"/>) раз.
        /// </summary>
        /// <param name="action"></param>
        /// <param name="minTimes"></param>
        /// <param name="maxTimes"></param>
        public static void ExecuteSeveralTimes([NotNull, InstantHandle] Action action, int minTimes, int maxTimes)
        {
            ExecuteSeveralTimes(action, GetRandomInt32(minTimes, maxTimes));
        }

        /// <summary>
        /// Выполнить указанное действие определённое число раз.
        /// </summary>
        /// <param name="action"></param>
        /// <param name="times"></param>
        public static void ExecuteSeveralTimes([NotNull, InstantHandle] Action action, int times)
        {
            for (var i = 0; i < times; i++)
                action();
        }

        public static IEnumerable<T> CreateSeveralItems<T>([NotNull] Func<T> fabric)
        {
            return CreateSeveralItems(fabric, 1, 10);
        }

        public static IEnumerable<T> CreateSeveralItems<T>([NotNull] Func<T> fabric, int minCount, int maxCount)
        {
            return CreateSeveralItems(fabric, GetRandomInt32(minCount, maxCount));
        }

        public static IEnumerable<T> CreateSeveralItems<T>([NotNull] Func<T> fabric, int count)
        {
            return Enumerable.Range(0, count).Select(_ => fabric());
        }
    }
}
