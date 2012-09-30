using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Resto.Framework.Common;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework
{
    [TestFixture]
    public class ListExtensionsTest
    {
        private class ListElement
        {
            public int SourceIndex { get; set; }
            public bool ToDelete { get; set; }
        }

        [Repeat(100)]
        [Test]
        public void RemoveAll()
        {
            IList<ListElement> sourceCollection = Enumerable.Range(0, Rand.GetRandomInt32(0, 10))
                                             .Select(i => new ListElement { SourceIndex = i })
                                             .ToList();

            var indexesToRemove = Enumerable.Range(0, Rand.GetRandomInt32(0, sourceCollection.Count))
                .Select(_ => Rand.GetRandomInt32(0, sourceCollection.Count))
                .Distinct();

            indexesToRemove.ForEach(i => sourceCollection[i].ToDelete = true);

            var expectedAfterRemove = sourceCollection.Where(i => !i.ToDelete).ToList();

            sourceCollection.RemoveAll(i => i.ToDelete);

            CollectionAssert.AreEqual(expectedAfterRemove, sourceCollection);
        }

        [Test]
        public void RemoveAllOnEmptyList()
        {
            IList<int> empty = new List<int>();
            empty.RemoveAll(i => Rand.GetRandomBool());

            CollectionAssert.AreEqual(new List<int>(), empty);
        }

        [Test]
        public void RemoveAll_NoElementsMatchesPredicate()
        {
            IList<int> actual = Enumerable.Range(0, Rand.GetRandomInt32(1, 4)).ToList();
            var expected = actual.ToList();

            actual.RemoveAll(i => false);

            CollectionAssert.AreEqual(expected, actual);
        }

        [Test]
        public void RemoveAll_AllElementsMatchesPredicate()
        {
            IList<int> actual = Enumerable.Range(0, Rand.GetRandomInt32(1, 4)).ToList();

            actual.RemoveAll(i => true);

            CollectionAssert.AreEqual(Enumerable.Empty<int>(), actual);
        }

        [Test]
        public void RemoveAll_BeginOfSequenceMatchesPredicate()
        {
            IList<ListElement> actual = Enumerable.Range(0, Rand.GetRandomInt32(3, 6))
                                                  .Select(i => new ListElement { SourceIndex = i })
                                                  .ToList();

            int countToRemove = Rand.GetRandomInt32(1, 4);
            actual.Take(countToRemove).ForEach(i => i.ToDelete = true);

            var expected = actual.Where(i => !i.ToDelete).ToList();

            actual.RemoveAll(i => i.ToDelete);

            CollectionAssert.AreEqual(expected, actual);
        }

        [Test]
        public void RemoveAll_EndOfSequenceMatchesPredicate()
        {
            IList<ListElement> actual = Enumerable.Range(0, Rand.GetRandomInt32(3, 6))
                                                  .Select(i => new ListElement { SourceIndex = i })
                                                  .ToList();

            int countToRemove = Rand.GetRandomInt32(1, 4);
            actual.TakeLast(countToRemove).ForEach(i => i.ToDelete = true);

            var expected = actual.Where(i => !i.ToDelete).ToList();

            actual.RemoveAll(i => i.ToDelete);

            CollectionAssert.AreEqual(expected, actual);
        }

        [Test]
        public void RemoveAll_CenterOfSequenceMatchesPredicate()
        {
            IList<ListElement> actual = Enumerable.Range(0, Rand.GetRandomInt32(6, 12))
                                                  .Select(i => new ListElement { SourceIndex = i })
                                                  .ToList();

            actual.Skip(actual.Count / 2).Take(3).ForEach(i => i.ToDelete = true);

            var expected = actual.Where(i => !i.ToDelete).ToList();

            actual.RemoveAll(i => i.ToDelete);

            CollectionAssert.AreEqual(expected, actual);
        }

        [Test]
        public void RemoveAll_BeginAndCenterOfSequenceMatchesPredicate()
        {
            IList<ListElement> actual = Enumerable.Range(0, Rand.GetRandomInt32(10, 20))
                                                  .Select(i => new ListElement { SourceIndex = i })
                                                  .ToList();

            actual.Skip(actual.Count / 2).Take(3).ForEach(i => i.ToDelete = true);

            int removeFromBeginCount = Rand.GetRandomInt32(1, actual.Count / 2 - 1);

            actual.Take(removeFromBeginCount).ForEach(i => i.ToDelete = true);

            var expected = actual.Where(i => !i.ToDelete).ToList();

            actual.RemoveAll(i => i.ToDelete);

            CollectionAssert.AreEqual(expected, actual);
        }

        [Test]
        public void RemoveAll_EndAndCenterOfSequenceMatchesPredicate()
        {
            IList<ListElement> actual = Enumerable.Range(0, Rand.GetRandomInt32(10, 20))
                                                  .Select(i => new ListElement { SourceIndex = i })
                                                  .ToList();

            actual.Skip(actual.Count / 2).Take(3).ForEach(i => i.ToDelete = true);

            var removeFromEndCount = Rand.GetRandomInt32(1, 3);

            actual.TakeLast(removeFromEndCount).ForEach(i => i.ToDelete = true);

            var expected = actual.Where(i => !i.ToDelete).ToList();

            actual.RemoveAll(i => i.ToDelete);

            CollectionAssert.AreEqual(expected, actual);
        }

        [Test]
        public void RemoveAll_BeginCenterAndEndOfSequenceMatchesPredicate()
        {
            IList<ListElement> actual = Enumerable.Range(0, Rand.GetRandomInt32(11, 30))
                                                  .Select(i => new ListElement { SourceIndex = i })
                                                  .ToList();

            var removeFromBeginCount = Rand.GetRandomInt32(1, 4);
            var removeFromEndCount = Rand.GetRandomInt32(1, 4);
            var removeFromCenterCount = Rand.GetRandomInt32(1, 4);

            actual.Take(removeFromBeginCount).ForEach(i => i.ToDelete = true);
            actual.Skip(actual.Count / 2 - 1).Take(removeFromCenterCount).ForEach(i => i.ToDelete = true);
            actual.TakeLast(removeFromEndCount).ForEach(i => i.ToDelete = true);

            var expected = actual.Where(i => !i.ToDelete).ToList();

            actual.RemoveAll(i => i.ToDelete);

            CollectionAssert.AreEqual(expected, actual);
        }

        [TestCase(new[] { 1, 2, 3, 4, 5 }, 1, new[] { 1, 2, 3, 4, 5 })]
        [TestCase(new[] { 1, 2, 3, 4, 5 }, 2, new[] { 1, 2 }, new[] { 3, 4, 5 })]
        [TestCase(new[] { 1, 2, 3, 4, 5 }, 3, new[] { 1 }, new[] { 2 }, new[] { 3, 4, 5 })]
        [TestCase(new[] { 1, 2, 3, 4, 5 }, 4, new[] { 1 }, new[] { 2 }, new[] { 3 }, new[] { 4, 5 })]
        [TestCase(new[] { 1, 2, 3, 4, 5 }, 5, new[] { 1 }, new[] { 2 }, new[] { 3 }, new[] { 4 }, new[] { 5 })]
        [TestCase(new[] { 1, 2, 3, 4, 5 }, 6, new int[] { }, ExpectedException = typeof(ArgumentOutOfRangeException))]
        [TestCase(new[] { 1, 2, 3, 4, 5 }, 0, new int[] { }, ExpectedException = typeof(ArgumentOutOfRangeException))]
        [Test]
        public void Split(int[] source, int chunksCount, params int[][] expected)
        {
            var actual = source.ToList().Split(chunksCount);
            EnumerableAssert.AreEqual(expected, actual, (x, y) => x.SequenceEqual(y));
        }
    }
}
