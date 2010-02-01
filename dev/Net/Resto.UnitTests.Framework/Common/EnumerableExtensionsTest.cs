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
        public void EnumerableExtensions_SequenceAdd()
        {
            CollectionAssert.AreEqual(new[] { 1 }, new int[0].SequenceAdd(1).ToArray());
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { 1, 2 }.SequenceAdd(3).ToArray());
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void EnumerableExtensions_SequenceAdd_NullSequenceException()
        {
            int[] arr = null;
            arr.SequenceAdd(1).ToArray();
        }

        [TestMethod]
        public void EnumerableExtensions_SequenceAddFirst()
        {
            CollectionAssert.AreEqual(new[] { 1 }, new int[0].SequenceAddFirst(1).ToArray());
            CollectionAssert.AreEqual(new[] { 0, 1, 2 }, new[] { 1, 2 }.SequenceAddFirst(0).ToArray());
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void EnumerableExtensions_SequenceAddFirst_NullSequenceException()
        {
            int[] arr = null;
            arr.SequenceAddFirst(1).ToArray();
        }

        [TestMethod]
        public void EnumerableExtensions_SequenceInsert()
        {
            var emptySeq = new int[0];
            CollectionAssert.AreEqual(new[] { 1 }, emptySeq.SequenceInsert(0, 1).ToArray());
            CollectionAssert.AreEqual(new[] { 1 }, emptySeq.SequenceInsert(1, 1).ToArray());

            var seq = new[] { 1, 2 };
            CollectionAssert.AreEqual(new[] { 3, 1, 2 }, seq.SequenceInsert(0, 3).ToArray());
            CollectionAssert.AreEqual(new[] { 1, 3, 2 }, seq.SequenceInsert(1, 3).ToArray());
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, seq.SequenceInsert(2, 3).ToArray());
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, seq.SequenceInsert(3, 3).ToArray());
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void EnumerableExtensions_SequenceInsert_NullSequenceException()
        {
            int[] arr = null;
            arr.SequenceInsert(0, 1).ToArray();
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void EnumerableExtensions_SequenceInsert_NegativeIndexException()
        {
            var seq = new[] { 1, 2 };
            CollectionAssert.AreEqual(new[] { 3, 1, 2 }, seq.SequenceInsert(-1, 3).ToArray());
        }

        [TestMethod]
        public void EnumerableExtensions_AsEnumerable()
        {
            CollectionAssert.AreEqual(new[] { 1 }, 1.AsSequence().ToArray());

            const string nullString = null;
            CollectionAssert.AreEqual(new[] { nullString }, nullString.AsSequence().ToArray());
        }

        [TestMethod]
        public void EnumerableExtensions_Merge()
        {
            var list1 = new List<int> { 1, 2, 3, 4 };
            var list2 = new List<string> { "один", "два", "три" };

            var result = list1.Merge(list2, (i, s) => i + " Ч " + s).ToArray();
            CollectionAssert.AreEqual(new[] { "1 Ч один", "2 Ч два", "3 Ч три" }, result);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void EnumerableExtensions_AtLeast1_NullSequenceException()
        {
            int[] arr = null;

            arr.AtLeast(1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void EnumerableExtensions_AtLeast2_NullSequenceException()
        {
            int[] arr = null;

            arr.AtLeast(1, i => true);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void EnumerableExtensions_AtLeast1_NegativeIndexException()
        {
            new[] { 1, 2, 3 }.AtLeast(-1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void EnumerableExtensions_AtLeast2_NegativeIndexException()
        {
            new[] { 1, 2, 3 }.AtLeast(-1, i => true);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void EnumerableExtensions_AtLeast2_NullPredicateException()
        {
            new[] { 1, 2, 3 }.AtLeast(-1, null);
        }

        [TestMethod]
        public void EnumerableExtensions_AtLeast1()
        {
            Assert.IsTrue(new[] { 1, 2, 3 }.AtLeast(0));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtLeast(1));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtLeast(2));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtLeast(3));
            Assert.IsFalse(new[] { 1, 2, 3 }.AtLeast(4));
            Assert.IsFalse(new[] { 1, 2, 3 }.AtLeast(5));
        }

        [TestMethod]
        public void EnumerableExtensions_AtLeast2()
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
        public void EnumerableExtensions_AtMost1_NullSequenceException()
        {
            int[] arr = null;

            arr.AtMost(1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void EnumerableExtensions_AtMost2_NullSequenceException()
        {
            int[] arr = null;

            arr.AtMost(1, i => true);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void EnumerableExtensions_AtMost1_NegativeIndexException()
        {
            new[] { 1, 2, 3 }.AtMost(-1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void EnumerableExtensions_AtMost2_NegativeIndexException()
        {
            new[] { 1, 2, 3 }.AtMost(-1, i => true);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void EnumerableExtensions_AtMost2_NullPredicateException()
        {
            new[] { 1, 2, 3 }.AtMost(-1, null);
        }

        [TestMethod]
        public void EnumerableExtensions_AtMost1()
        {
            Assert.IsFalse(new[] { 1, 2, 3 }.AtMost(0));
            Assert.IsFalse(new[] { 1, 2, 3 }.AtMost(1));
            Assert.IsFalse(new[] { 1, 2, 3 }.AtMost(2));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtMost(3));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtMost(4));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtMost(5));
        }

        [TestMethod]
        public void EnumerableExtensions_AtMost2()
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
        public void EnumerableExtensions_IndexOf1()
        {
            var arr = new[] { 2, 4, 6 };
            Assert.AreEqual(1, arr.IndexOf(4));
            Assert.AreEqual(-1, arr.IndexOf(1));

            var arr2 = new[] { new IntAbs(2), new IntAbs(4), new IntAbs(6) };
            Assert.AreEqual(2, arr2.IndexOf(new IntAbs(-6)));
            Assert.AreEqual(-1, arr2.IndexOf(new IntAbs(2)));
        }

        [TestMethod]
        public void EnumerableExtensions_IndexOf2()
        {
            var arr = new[] { 4, 5, 6, 7 };
            Assert.AreEqual(3, arr.IndexOf(i => i > 6));
            Assert.AreEqual(-1, arr.IndexOf(i => i < 0));
        }

        [TestMethod]
        public void EnumerableExtensions_SequenceForEach()
        {
            var arr = new[] { 4, 5, 6 };
            var lst = new List<int>();
            var seq = arr.SequenceForEach(lst.Add);
            EnumerableAssert.AreEqual(new int[0], lst);
            EnumerableAssert.AreEqual(arr, seq);
            EnumerableAssert.AreEqual(arr, lst);
            EnumerableAssert.AreEqual(arr, arr.SequenceForEach(i => lst.AddRange(new[] { 0, i })));
            EnumerableAssert.AreEqual(new[] { 4, 5, 6, 0, 4, 0, 5, 0, 6 }, lst);
        }

        [TestMethod]
        public void EnumerableExtensions_ForEach()
        {
            var arr = new[] { 4, 5, 6 };
            var lst = new List<int>();
            arr.ForEach(lst.Add);
            EnumerableAssert.AreEqual(arr, lst);
            arr.ForEach(i => lst.AddRange(new[] { 0, i }));
            EnumerableAssert.AreEqual(new[] { 4, 5, 6, 0, 4, 0, 5, 0, 6 }, lst);
        }

        [TestMethod]
        public void EnumerableExtensions_SelectManyWithSeparator_SingleItem_SingleSeparator()
        {
            var arr = new[] { 2 };
            var sep = new[] { 5 };
            EnumerableAssert.AreEqual(new[] { 2 }, arr.SelectManyWithSeparator(i => new[] { i }, sep));
            EnumerableAssert.AreEqual(new[] { 3, 4 }, arr.SelectManyWithSeparator(i => new[] { i + 1, i + 2 }, sep));
        }

        [TestMethod]
        public void EnumerableExtensions_SelectManyWithSeparator_SingleItem_MultSeparator()
        {
            var arr = new[] { 2 };
            var sep = new[] { 5, 6 };
            EnumerableAssert.AreEqual(new[] { 2 }, arr.SelectManyWithSeparator(i => new[] { i }, sep));
            EnumerableAssert.AreEqual(new[] { 3, 4 }, arr.SelectManyWithSeparator(i => new[] { i + 1, i + 2 }, sep));
        }

        [TestMethod]
        public void EnumerableExtensions_SelectManyWithSeparator_MultItems_SingleSeparator()
        {
            var arr = new[] { 2, 4 };
            var sep = new[] { 5 };
            EnumerableAssert.AreEqual(new[] { 2, 5, 4 }, arr.SelectManyWithSeparator(i => new[] { i }, sep));
            EnumerableAssert.AreEqual(new[] { 3, 4, 5, 5, 6 }, arr.SelectManyWithSeparator(i => new[] { i + 1, i + 2 }, sep));
        }

        [TestMethod]
        public void EnumerableExtensions_SelectManyWithSeparator_MultItems_MultSeparator()
        {
            var arr = new[] { 2, 4 };
            var sep = new[] { 5, 7 };
            EnumerableAssert.AreEqual(new[] { 2, 5, 7, 4 }, arr.SelectManyWithSeparator(i => new[] { i }, sep));
            EnumerableAssert.AreEqual(new[] { 3, 4, 5, 7, 5, 6 }, arr.SelectManyWithSeparator(i => new[] { i + 1, i + 2 }, sep));
        }

        [TestMethod]
        public void EnumerableExtensions_SelectManyWithSeparator_NoItems()
        {
            var arr = new int[0];
            var sep = new[] { 5 };
            EnumerableAssert.AreEqual(new int[0], arr.SelectManyWithSeparator(i => new[] { i }, sep));
            EnumerableAssert.AreEqual(new int[0], arr.SelectManyWithSeparator(i => new[] { i + 1, i + 2 }, sep));
            sep = new[] { 5, 7 };
            EnumerableAssert.AreEqual(new int[0], arr.SelectManyWithSeparator(i => new[] { i }, sep));
            EnumerableAssert.AreEqual(new int[0], arr.SelectManyWithSeparator(i => new[] { i + 1, i + 2 }, sep));
        }

        [TestMethod]
        public void EnumerableExtensions_SelectManyWithSeparator_NoSeparator()
        {
            var arr = new[] { 2 };
            var sep = new int[0];
            EnumerableAssert.AreEqual(new[] { 2 }, arr.SelectManyWithSeparator(i => new[] { i }, sep));
            EnumerableAssert.AreEqual(new[] { 3, 4 }, arr.SelectManyWithSeparator(i => new[] { i + 1, i + 2 }, sep));
            arr = new[] { 2, 4 };
            EnumerableAssert.AreEqual(new[] { 2, 4 }, arr.SelectManyWithSeparator(i => new[] { i }, sep));
            EnumerableAssert.AreEqual(new[] { 3, 4, 5, 6 }, arr.SelectManyWithSeparator(i => new[] { i + 1, i + 2 }, sep));
        }

        private class IntAbs
        {
            private readonly int a;
            public IntAbs(int a) { this.a = a; }
            public override bool Equals(object obj) { return ((IntAbs)obj).a == -a; }
            public override int GetHashCode() { return Math.Abs(a).GetHashCode(); }
        }

        [TestMethod]
        public void EnumerableExtensions_Distinct()
        {
            var arr = new[] { 2, 2, 3, 0, 99, 0 };
            EnumerableAssert.AreEqual(new[] { 2, 3, 0, 99 }, arr.Distinct((x, y) => x == y));
        }
    }
}
