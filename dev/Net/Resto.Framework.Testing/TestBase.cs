using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace Resto.Framework.Testing
{
    [TestClass]
    public abstract class TestBase
    {
        protected internal MockFactory Mockery;
        private static readonly StringBuilder RandomStringBuilder;
        private static readonly Random RandomNumbers;
        
        static TestBase()
        {
            RandomStringBuilder = new StringBuilder();
            RandomNumbers = new Random();
        }

        public TestContext TestContext { get; set; }

        [TestInitialize]
        public void BaseTestInitialize()
        {
            Mockery = new MockFactory(MockBehavior.Strict);
            TestInitialize();
        }

        [TestCleanup]
        public void BaseTestCleanup()
        {
            TestCleanup();
        }

        protected virtual void TestInitialize() { }

        protected virtual void TestCleanup() { }

        protected IEnumerable<T> GetMockedObjects<T>(int count) where T : class
        {
            for (int i = 0; i < count; i++)
            {
                yield return Mockery.Create<T>().Object;
            }
        }

        protected IEnumerable<IMock<T>> GetMocks<T>(int count) where T : class 
        {
            for (int i = 0; i < count; i++)
            {
                yield return Mockery.Create<T>();
            }
        }

        #region Base Types Helpers

        public static bool GetRandomBool()
        {
            return GetRandomInt32(0, 2) == 1;
        }

        public static char GetRandomChar()
        {
            return GetRandomChar(0x0000, 0xFFFF);
        }

        public static char GetRandomChar(int minValue, int maxValue)
        {
            return (char)GetRandomInt32(minValue, maxValue);
        }

        public static decimal GetRandomDecimal(int maxIntSize, int maxFractSize)
        {
            return (decimal)GetRandomDouble(maxIntSize, maxFractSize);
        }

        public static double GetRandomDouble(int maxIntSize, int maxFractSize)
        {
            var intSize = GetRandomInt32(0, maxIntSize + 1);
            var fractSize = GetRandomInt32(0, maxFractSize + 1);
            var intPart = GetRandomInt32(0, (int)Math.Pow(10, intSize));
            var fractPart = GetRandomInt32(0, (int)Math.Pow(10, fractSize));

            return fractPart*Math.Pow(0.1, fractSize) + intPart;
        }

        public static int GetRandomInt32()
        {
            return GetRandomInt32(int.MinValue, int.MaxValue);
        }

        public static int GetRandomInt32(int minValue, int maxValue)
        {
            return RandomNumbers.Next(minValue, maxValue);
        }

        public static string GetRandomString(int length)
        {
            RandomStringBuilder.Remove(0, RandomStringBuilder.Length);
            for (var i = 0; i < length; i++)
            {
                RandomStringBuilder.Append(GetRandomChar());
            }
            return RandomStringBuilder.ToString();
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
                RandomStringBuilder.Append(GetRandomBool()
                                               ? GetRandomChar(MIN_VALUE_UPPER, MAX_VALUE_UPPER)
                                               : GetRandomChar(MIN_VALUE_LOWER, MAX_VALUE_LOWER));
            }
            return RandomStringBuilder.ToString();
        }

        public static T GetRandomObject<T>(params T[] objects)
        {
            return objects[GetRandomInt32(0, objects.Length)];
        }

        public static void Shuffle<T>(IList<T> items)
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

        #endregion
    }
}