using NUnit.Framework;
using Resto.Framework.Src;

namespace Resto.UnitTests.Framework
{
    [TestFixture]
    public sealed class TimeStampTest
    {
        /// <summary>
        /// 2 ^ 32.
        /// </summary>
        private const long TwoInPower32 = 4294967296;

        /// <summary>
        /// Проверяет вычисление разницы между двумя моментами времени.
        /// </summary>
        /// <param name="minuendTicks">Более поздний момент времени.</param>
        /// <param name="subtrahendTicks">Более ранний момент времени.</param>
        /// <param name="expectedElapsedTime">Ожидаемый промежуток времени, который прошёл от более раннего до более позднего момента.</param>
        [TestCase(0, 0, 0)]
        [TestCase(-100, -100, 0)]
        [TestCase(42, 42, 0)]
        [TestCase(100, 0, 100)]
        [TestCase(500000, 100000, 400000)]
        [TestCase(0, 1, TwoInPower32 - 1)]
        [TestCase(0, 42, TwoInPower32 - 42)]
        [TestCase(1000, 5000, TwoInPower32 - 4000)]
        [TestCase(int.MinValue, int.MaxValue, 1)]
        [TestCase(int.MaxValue, int.MinValue, TwoInPower32 - 1)]
        [TestCase(int.MinValue, 0, -(long)int.MinValue)]
        [TestCase(int.MaxValue, 0, int.MaxValue)]
        [TestCase(0, int.MinValue, int.MaxValue + 1L)]
        [TestCase(int.MinValue, 0, int.MaxValue + 1L)]
        [TestCase(0, int.MaxValue, -(long)int.MinValue + 1L)]
        [Test]
        public void MinusOperator(int minuendTicks, int subtrahendTicks, long expectedElapsedTime)
        {
            var minuend = TimeStamp.CreateForTest(minuendTicks);
            var subtrahend = TimeStamp.CreateForTest(subtrahendTicks);
            var actualElapsedTime = minuend - subtrahend;

            Assert.AreEqual(expectedElapsedTime, actualElapsedTime.TotalMilliseconds,
                "Case: {0} - {1} = {2}", minuendTicks, subtrahendTicks, expectedElapsedTime);
        }

        [TestCase(0, 0)]
        [TestCase(42, 42)]
        [TestCase(-100, -100)]
        [TestCase(int.MinValue, int.MinValue)]
        [TestCase(int.MaxValue, int.MaxValue)]
        [Test]
        public void CompareEqualValues(int xTicks, int yTicks)
        {
            var x = TimeStamp.CreateForTest(xTicks);
            var y = TimeStamp.CreateForTest(yTicks);

            Assert.AreEqual(0, x.CompareTo(y), "Case: {0} == {1}.", x, y);
            Assert.AreEqual(0, y.CompareTo(x), "Case: {0} == {1}.", y, x);
        }

        [TestCase(1, 0)]
        [TestCase(10000000, 0)]
        [TestCase(402, 401)]
        [TestCase(-401, -402)]
        [TestCase(401, -402)]
        [TestCase(int.MinValue, 0)]
        [TestCase(int.MinValue + 5, 5)]
        [TestCase(-1, int.MaxValue)]
        [Test]
        public void CompareDifferentValues(int greaterTicks, int lessTicks)
        {
            var greaterTimeStamp = TimeStamp.CreateForTest(greaterTicks);
            var lessTimeStamp = TimeStamp.CreateForTest(lessTicks);

            Assert.Greater(greaterTimeStamp.CompareTo(lessTimeStamp), 0, "Case: {0} > {1}", greaterTicks, lessTicks);
            Assert.Less(lessTimeStamp.CompareTo(greaterTimeStamp), 0, "Case: {0} < {1}", lessTicks, greaterTicks);
        }
    }
}
