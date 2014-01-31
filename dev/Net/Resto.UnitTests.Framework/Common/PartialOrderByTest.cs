using System;
using System.Collections.Generic;
using System.Linq;

using NUnit.Framework;

using Resto.Framework.Common;
using Resto.Framework.Src.Common;

namespace Resto.UnitTests.Framework.Common
{
    [TestFixture]
    public sealed class PartialOrderByTest
    {
        #region Arguments Check
        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void PartialOrderBy_NullSourceGoesToException1()
        {
            EnumerableExtensions.PartialOrderBy<int, int>(null, _ => _, 0);
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void PartialOrderBy_NullSourceGoesToException2()
        {
            EnumerableExtensions.PartialOrderBy<int, int>(null, _ => _, Comparer<int>.Default, 0);
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void PartialOrderBy_NullKeySelectorGoesToException1()
        {
            Enumerable.Empty<int>().PartialOrderBy<int, int>(null, 0);
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void PartialOrderBy_NullKeySelectorGoesToException2()
        {
            Enumerable.Empty<int>().PartialOrderBy<int, int>(null, Comparer<int>.Default, 0);
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void PartialOrderBy_NullComparerGoesToException()
        {
            Enumerable.Empty<int>().PartialOrderBy<int, int>(_ => _, null, 0);
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void PartialOrderByDescending_NullSourceGoesToException1()
        {
            EnumerableExtensions.PartialOrderByDescending<int, int>(null, _ => _, 0);
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void PartialOrderByDescending_NullSourceGoesToException2()
        {
            EnumerableExtensions.PartialOrderByDescending<int, int>(null, _ => _, Comparer<int>.Default, 0);
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void PartialOrderByDescending_NullKeySelectorGoesToException1()
        {
            Enumerable.Empty<int>().PartialOrderByDescending<int, int>(null, 0);
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void PartialOrderByDescending_NullKeySelectorGoesToException2()
        {
            Enumerable.Empty<int>().PartialOrderByDescending<int, int>(null, Comparer<int>.Default, 0);
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void PartialOrderByDescending_NullComparerGoesToException()
        {
            Enumerable.Empty<int>().PartialOrderByDescending<int, int>(_ => _, null, 0);
        }
        #endregion

        [Test]
        public void PartialOrderBy_Ordering()
        {
            var reverseComparer = new ReverseComparer<int>(Comparer<int>.Default);

            foreach (var testData in GetTestData())
            {
                CollectionAssert.AreEqual(testData.Item1.OrderBy(_ => _).Take(testData.Item2), testData.Item1.PartialOrderBy(_ => _, testData.Item2));
                CollectionAssert.AreEqual(testData.Item1.OrderByDescending(_ => _).Take(testData.Item2), testData.Item1.PartialOrderByDescending(_ => _, testData.Item2));

                CollectionAssert.AreEqual(testData.Item1.OrderBy(_ => _).Take(testData.Item2), testData.Item1.PartialOrderByDescending(_ => _, reverseComparer, testData.Item2));
                CollectionAssert.AreEqual(testData.Item1.OrderByDescending(_ => _).Take(testData.Item2), testData.Item1.PartialOrderBy(_ => _, reverseComparer, testData.Item2));
            }
        }

        private static IEnumerable<Tuple<int[], int>> GetTestData()
        {
            for (var i = 0; i < 100; i++)
            {
                var rand = new Random(DateTime.Now.Millisecond);

                var totalCount = rand.Next(5000, 10000);
                var sortCount = rand.Next(50, 100);

                var randomData = Enumerable.Range(0, totalCount).Select(_ => rand.Next()).ToArray();

                yield return Tuple.Create(randomData, sortCount);
            }

            yield return Tuple.Create(Enumerable.Repeat(42, 500).ToArray(), 10);

            yield return Tuple.Create(new[] { 13, int.MaxValue, -9, 0, int.MinValue, 11, 0 }, 3);
        }

        [Test]
        [TestCase(-1, 0)]
        [TestCase(0, 0)]
        [TestCase(1, 1)]
        [TestCase(5, 5)]
        [TestCase(10, 10)]
        [TestCase(11, 10)]
        public void PartialOrderBy_CountTest(int count, int resultCount)
        {
            Assert.AreEqual(resultCount, Enumerable.Range(0, 10).PartialOrderBy(_ => _, count).Count());
            Assert.AreEqual(resultCount, Enumerable.Range(0, 10).PartialOrderByDescending(_ => _, count).Count());
        }
    }
}