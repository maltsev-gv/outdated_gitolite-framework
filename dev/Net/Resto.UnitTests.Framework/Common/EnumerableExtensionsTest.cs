using System;
using System.Collections.Generic;
using System.Linq;
using Resto.Framework.Common;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common
{
    [TestClass]
    public class EnumerableExtensionsTest
    {
        // ReSharper disable AssignNullToNotNullAttribute
        [TestMethod]
        public void AddTest()
        {
            CollectionAssert.AreEqual(new[] { 1 }, new int[0].Add(1).ToArray());
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { 1, 2 }.Add(3).ToArray());
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void AddNullSequenceExceptionTest()
        {
            int[] arr = null;
            arr.Add(1).ToArray();
        }

        [TestMethod]
        public void AddFirstTest()
        {
            CollectionAssert.AreEqual(new[] { 1 }, new int[0].AddFirst(1).ToArray());
            CollectionAssert.AreEqual(new[] { 0, 1, 2 }, new[] { 1, 2 }.AddFirst(0).ToArray());
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void AddFirstNullSequenceExceptionTest()
        {
            int[] arr = null;
            arr.AddFirst(1).ToArray();
        }

        [TestMethod]
        public void InsertTest()
        {
            var emptySeq = new int[0];
            CollectionAssert.AreEqual(new[] { 1 }, emptySeq.Insert(0, 1).ToArray());
            CollectionAssert.AreEqual(new[] { 1 }, emptySeq.Insert(1, 1).ToArray());

            var seq = new[] { 1, 2 };
            CollectionAssert.AreEqual(new[] { 3, 1, 2 }, seq.Insert(0, 3).ToArray());
            CollectionAssert.AreEqual(new[] { 1, 3, 2 }, seq.Insert(1, 3).ToArray());
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, seq.Insert(2, 3).ToArray());
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, seq.Insert(3, 3).ToArray());
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void InsertNullSequenceExceptionTest()
        {
            int[] arr = null;
            arr.Insert(0, 1).ToArray();
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void InsertNegativeIndexExceptionTest()
        {
            var seq = new[] { 1, 2 };
            CollectionAssert.AreEqual(new[] { 3, 1, 2 }, seq.Insert(-1, 3).ToArray());
        }

        [TestMethod]
        public void AsEnumerableTest()
        {
            CollectionAssert.AreEqual(new[] { 1 }, 1.AsEnumerable().ToArray());

            const string nullString = null;
            CollectionAssert.AreEqual(new[] { nullString }, nullString.AsEnumerable().ToArray());
        }

        [TestMethod]
        public void MergeTest()
        {
            var list1 = new List<int> { 1, 2, 3, 4 };
            var list2 = new List<string> { "один", "два", "три" };

            var result = list1.Merge(list2, (i, s) => i + " — " + s).ToArray();
            CollectionAssert.AreEqual(new[] { "1 — один", "2 — два", "3 — три" }, result);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void AtLeast1NullSequenceExceptionTest()
        {
            int[] arr = null;

            arr.AtLeast(1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void AtLeast2NullSequenceExceptionTest()
        {
            int[] arr = null;

            arr.AtLeast(1, i => true);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void AtLeast1NegativeIndexExceptionTest()
        {
            new[] { 1, 2, 3 }.AtLeast(-1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void AtLeast2NegativeIndexExceptionTest()
        {
            new[] { 1, 2, 3 }.AtLeast(-1, i => true);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void AtLeast2NullPredicateExceptionTest()
        {
            new[] { 1, 2, 3 }.AtLeast(-1, null);
        }

        [TestMethod]
        public void AtLeast1Test()
        {
            Assert.IsTrue(new[] { 1, 2, 3 }.AtLeast(0));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtLeast(1));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtLeast(2));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtLeast(3));
            Assert.IsFalse(new[] { 1, 2, 3 }.AtLeast(4));
            Assert.IsFalse(new[] { 1, 2, 3 }.AtLeast(5));
        }

        [TestMethod]
        public void AtLeast2Test()
        {
            Func<int, bool> predicate = i => i % 2 == 1;

            Assert.IsTrue(new[] { 1, 2, 3 }.AtLeast(0, predicate));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtLeast(1, predicate));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtLeast(2, predicate));
            Assert.IsFalse(new[] { 1, 2, 3 }.AtLeast(3, predicate));
            Assert.IsFalse(new[] { 1, 2, 3 }.AtLeast(4, predicate));
            Assert.IsFalse(new[] { 1, 2, 3 }.AtLeast(5, predicate));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void AtMost1NullSequenceExceptionTest()
        {
            int[] arr = null;

            arr.AtMost(1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void AtMost2NullSequenceExceptionTest()
        {
            int[] arr = null;

            arr.AtMost(1, i => true);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void AtMost1NegativeIndexExceptionTest()
        {
            new[] { 1, 2, 3 }.AtMost(-1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void AtMost2NegativeIndexExceptionTest()
        {
            new[] { 1, 2, 3 }.AtMost(-1, i => true);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void AtMost2NullPredicateExceptionTest()
        {
            new[] { 1, 2, 3 }.AtMost(-1, null);
        }

        [TestMethod]
        public void AtMost1Test()
        {
            Assert.IsFalse(new[] { 1, 2, 3 }.AtMost(0));
            Assert.IsFalse(new[] { 1, 2, 3 }.AtMost(1));
            Assert.IsFalse(new[] { 1, 2, 3 }.AtMost(2));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtMost(3));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtMost(4));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtMost(5));
        }

        [TestMethod]
        public void AtMost2Test()
        {
            Func<int, bool> predicate = i => i % 2 == 1;

            Assert.IsFalse(new[] { 1, 2, 3 }.AtMost(0, predicate));
            Assert.IsFalse(new[] { 1, 2, 3 }.AtMost(1, predicate));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtMost(2, predicate));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtMost(3, predicate));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtMost(4, predicate));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtMost(5, predicate));
        }

        [TestMethod]
        public void IndexOf1Test()
        {
            var arr = new[] { 2, 4, 6 };
            Assert.AreEqual(1, arr.IndexOf(4));
            Assert.AreEqual(-1, arr.IndexOf(1));

            var arr2 = new[] { new IntAbs(2), new IntAbs(4), new IntAbs(6) };
            Assert.AreEqual(2, arr2.IndexOf(new IntAbs(-6)));
            Assert.AreEqual(-1, arr2.IndexOf(new IntAbs(2)));
        }

        [TestMethod]
        public void IndexOf2Test()
        {
            var arr = new[] { 4, 5, 6, 7 };
            Assert.AreEqual(3, arr.IndexOf(i => i > 6));
            Assert.AreEqual(-1, arr.IndexOf(i => i < 0));
        }

        [TestMethod]
        public void ForEachTest()
        {
            var arr = new[] { 4, 5, 6 };
            var lst = new List<int>();
            EnumerableAssert.AreEqual(arr, arr.ForEach(lst.Add));
            EnumerableAssert.AreEqual(arr, lst);
            EnumerableAssert.AreEqual(arr, arr.ForEach(i => lst.AddRange(new[] { 0, i })));
            EnumerableAssert.AreEqual(new[] { 4, 5, 6, 0, 4, 0, 5, 0, 6 }, lst);
        }

        private class IntAbs
        {
            private readonly int a;
            public IntAbs(int a) { this.a = a; }
            public override bool Equals(object obj) { return ((IntAbs)obj).a == -a; }
            public override int GetHashCode() { return Math.Abs(a).GetHashCode(); }
        }
    }
}
