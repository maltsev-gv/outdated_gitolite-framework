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


        public static bool GetRandomBool()
        {
            return WriteLog("Random bool: ", GetRandomBoolInternal());
        }

        public static char GetRandomChar()
        {
            return WriteLog("Random char: ", GetRandomCharInternal());
        }

        public static char GetRandomChar(int minValue, int maxValue)
        {
            return WriteLog("Random char: ", GetRandomCharInternal(minValue, maxValue));
        }

        public static decimal GetRandomDecimal(int maxIntSize, int maxFractSize)
        {
            return WriteLog("Random decimal: ", (decimal)GetRandomDoubleInternal(maxIntSize, maxFractSize));
        }

        public static decimal GetRandomPrice()
        {
            return WriteLog("Random price: ", (decimal)GetRandomDoubleInternal(5, 2));
        }

        public static decimal GetRandomAmount()
        {
            return WriteLog("Random amount: ", Math.Max((decimal)GetRandomDoubleInternal(3, 3), 0.001m));
        }

        public static double GetRandomDouble(int maxIntSize, int maxFractSize)
        {
            return WriteLog("Random double: ", GetRandomDoubleInternal(maxIntSize, maxFractSize));
        }

        public static int GetRandomInt32()
        {
            return WriteLog("Random int: ", GetRandomInt32Internal(Int32.MinValue, Int32.MaxValue));
        }

        public static int GetRandomInt32(int minValue, int maxValue)
        {
            return WriteLog("Random int: ", GetRandomInt32Internal(minValue, maxValue));
        }

        public static long GetRandomInt64()
        {
            var bytes = new byte[8];
            RandomNumbers.NextBytes(bytes);
            return BitConverter.ToInt64(bytes, 0);
        }

        public static TimeSpan GetRandomTimeSpan()
        {
            return TimeSpan.FromTicks(GetRandomInt64());
        }

        private static TimeSpan maxOffset = DateTime.MaxValue - DateTime.MinValue;

        public static DateTime GetRandomDateTime()
        {
            return WriteLog("Random date: ", new DateTime(DateTime.MinValue.Ticks + GetRandomInt32(0, Math.Abs((int)maxOffset.Ticks))));
        }

        public static DateTime GetRandomDateTime(DateTime minValue)
        {
            return GetRandomDateTime(minValue, DateTime.MaxValue);
        }

        public static DateTime GetRandomDateTime(DateTime minValue, DateTime maxValue)
        {
            if (minValue > maxValue)
                throw new ArgumentException("Min value cannot be greater than max value.");

            return WriteLog("Random date: ", new DateTime(minValue.Ticks + GetRandomInt32(0, Math.Abs((int)(maxValue.Ticks - minValue.Ticks)))));
        }

        public static string GetRandomString(int length)
        {
            RandomStringBuilder.Remove(0, RandomStringBuilder.Length);
            for (var i = 0; i < length; i++)
            {
                RandomStringBuilder.Append(GetRandomCharInternal());
            }
            return WriteLog("Random string: ", RandomStringBuilder.ToString());
        }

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

        public static string GetRandomStringLatin1(int length)
        {
            const int MIN_VALUE_UPPER = (int)'A';
            const int MAX_VALUE_UPPER = (int)'Z';
            const int MIN_VALUE_LOWER = (int)'a';
            const int MAX_VALUE_LOWER = (int)'z';

            RandomStringBuilder.Remove(0, RandomStringBuilder.Length);

            for (var i = 0; i < length; i++)
            {
                RandomStringBuilder.Append(GetRandomBoolInternal()
                    ? GetRandomCharInternal(MIN_VALUE_UPPER, MAX_VALUE_UPPER)
                    : GetRandomCharInternal(MIN_VALUE_LOWER, MAX_VALUE_LOWER));
            }
            return WriteLog("Random Latin1 string: ", RandomStringBuilder.ToString());
        }

        public static string GetRandomStringNumber(int length)
        {
            RandomStringBuilder.Length = 0;

            for (var i = 0; i < length; i++)
            {
                RandomStringBuilder.Append(GetRandomCharInternal('0', '9'));
            }
            return WriteLog("Random Latin1 alphanumeric string: ", RandomStringBuilder.ToString());
        }

        public static string GetRandomStringLatin1AlphaNum(int length)
        {
            // ReSharper disable CharImplicitlyConvertedToNumeric
            var MIN_MAX_VALUES = new[] {
                new int[] {'A', 'Z' },
                new int[] {'a', 'z' },
                new int[] {'0', '9' }
            };
            // ReSharper restore CharImplicitlyConvertedToNumeric

            RandomStringBuilder.Remove(0, RandomStringBuilder.Length);

            for (var i = 0; i < length; i++)
            {
                int charType = GetRandomInt32Internal(0, 3);
                RandomStringBuilder.Append(GetRandomCharInternal(MIN_MAX_VALUES[charType][0], MIN_MAX_VALUES[charType][1]));
            }
            return WriteLog("Random Latin1 alphanumeric string: ", RandomStringBuilder.ToString());
        }

        private static double GetRandomDoubleInternal(int maxIntSize, int maxFractSize)
        {
            var intSize = GetRandomInt32Internal(0, maxIntSize + 1);
            var fractSize = GetRandomInt32Internal(0, maxFractSize + 1);
            var intPart = GetRandomInt32Internal(0, (int)Math.Pow(10, intSize));
            var fractPart = GetRandomInt32Internal(0, (int)Math.Pow(10, fractSize));

            return fractPart * Math.Pow(0.1, fractSize) + intPart;
        }

        private static bool GetRandomBoolInternal()
        {
            return GetRandomInt32Internal(0, 2) == 1;
        }

        private static char GetRandomCharInternal()
        {
            return (char)GetRandomInt32Internal(0x0000, 0xFFFF);
        }

        private static char GetRandomCharInternal(int minValue, int maxValue)
        {
            return (char)GetRandomInt32Internal(minValue, maxValue);
        }

        private static int GetRandomInt32Internal(int minValue, int maxValue)
        {
            return RandomNumbers.Next(minValue, maxValue);
        }

        public static T GetRandomObject<T>(params T[] objects)
        {
            return objects[GetRandomInt32(0, objects.Length - 1)];
        }

        public static ICollection<T> GetRandomObjects<T>([NotNull] ICollection<T> objects)
        {
            if (objects == null)
                throw new ArgumentNullException("objects");

            var objectsCount = objects.Count;
            var randomCount = GetRandomInt32(0, objectsCount + 1);
            if (randomCount == objects.Count)
                return Shuffle(objects);

            var indexes = new HashSet<int>();
            var resultObjects = new List<T>();
            while (randomCount-- > 0)
            {
                var randomIndex = GetRandomInt32(0, objectsCount);
                if (indexes.Add(randomIndex))
                    resultObjects.Add(objects.ElementAt(randomCount));
            }

            return resultObjects;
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
        public static void ExecuteSeveralTimes([NotNull] Action action)
        {
            ExecuteSeveralTimes(action, 1, 10);
        }

        /// <summary>
        /// Выполнить указанное действие несколько (<paramref name="minTimes"/>..<paramref name="maxTimes"/>) раз.
        /// </summary>
        /// <param name="action"></param>
        /// <param name="minTimes"></param>
        /// <param name="maxTimes"></param>
        public static void ExecuteSeveralTimes([NotNull] Action action, int minTimes, int maxTimes)
        {
            ExecuteSeveralTimes(action, GetRandomInt32(minTimes, maxTimes));
        }

        /// <summary>
        /// Выполнить указанное действие определённое число раз.
        /// </summary>
        /// <param name="action"></param>
        /// <param name="times"></param>
        public static void ExecuteSeveralTimes([NotNull] Action action, int times)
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
