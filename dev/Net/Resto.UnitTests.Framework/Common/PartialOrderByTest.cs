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

        [Test, Repeat(100)]
        public void PartialOrderBy_Ordering_RandomValues()
        {
            var reverseComparer = new ReverseComparer<int>(Comparer<int>.Default);

            var rand = new Random(DateTime.Now.Millisecond);

            var values = Enumerable.Range(0, rand.Next(5000, 10000)).Select(_ => rand.Next()).ToArray();
            var count = rand.Next(50, 100);

            CollectionAssert.AreEqual(values.OrderBy(_ => _).Take(count), values.PartialOrderBy(_ => _, count));
            CollectionAssert.AreEqual(values.OrderByDescending(_ => _).Take(count), values.PartialOrderByDescending(_ => _, count));

            CollectionAssert.AreEqual(values.OrderBy(_ => _).Take(count), values.PartialOrderByDescending(_ => _, reverseComparer, count));
            CollectionAssert.AreEqual(values.OrderByDescending(_ => _).Take(count), values.PartialOrderBy(_ => _, reverseComparer, count));
        }

        [Test]
        public void PartialOrderBy_Ordering_SameValues()
        {
            var reverseComparer = new ReverseComparer<int>(Comparer<int>.Default);

            var values = Enumerable.Repeat(42, 500).ToArray();
            const int Count = 10;

            CollectionAssert.AreEqual(values.OrderBy(_ => _).Take(Count), values.PartialOrderBy(_ => _, Count));
            CollectionAssert.AreEqual(values.OrderByDescending(_ => _).Take(Count), values.PartialOrderByDescending(_ => _, Count));

            CollectionAssert.AreEqual(values.OrderBy(_ => _).Take(Count), values.PartialOrderByDescending(_ => _, reverseComparer, Count));
            CollectionAssert.AreEqual(values.OrderByDescending(_ => _).Take(Count), values.PartialOrderBy(_ => _, reverseComparer, Count));
        }

        [Test]
        public void PartialOrderBy_Ordering_PredefinedValues()
        {
            var reverseComparer = new ReverseComparer<int>(Comparer<int>.Default);

            var values = new[] { 13, int.MaxValue, -9, 0, int.MinValue, 11, 0 };
            const int Count = 3;

            CollectionAssert.AreEqual(values.OrderBy(_ => _).Take(Count), values.PartialOrderBy(_ => _, Count));
            CollectionAssert.AreEqual(values.OrderByDescending(_ => _).Take(Count), values.PartialOrderByDescending(_ => _, Count));

            CollectionAssert.AreEqual(values.OrderBy(_ => _).Take(Count), values.PartialOrderByDescending(_ => _, reverseComparer, Count));
            CollectionAssert.AreEqual(values.OrderByDescending(_ => _).Take(Count), values.PartialOrderBy(_ => _, reverseComparer, Count));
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