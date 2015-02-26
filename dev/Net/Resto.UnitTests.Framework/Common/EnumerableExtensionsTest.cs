using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Resto.Framework.Common;
using NUnit.Framework;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common
{
    [TestFixture]
    public sealed class EnumerableExtensionsTest
    {
        // ReSharper disable AssignNullToNotNullAttribute
        [Test]
        public void EnumerableExtensions_ContinueWith()
        {
            CollectionAssert.AreEqual(new[] { 1 }, new int[0].ContinueWith(1).ToArray());
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { 1, 2 }.ContinueWith(3).ToArray());
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void EnumerableExtensions_ContinueWith_NullSequenceException()
        {
            int[] arr = null;
            arr.ContinueWith(1).ToArray();
        }

        [Test]
        public void EnumerableExtensions_ContinueWith_Params()
        {
            CollectionAssert.AreEqual(new[] { 1, 2 }, new int[0].ContinueWith(1, 2).ToArray());
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { 1, 2 }.ContinueWith(3, 4).ToArray());
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void EnumerableExtensions_ContinueWith_Params_NullSequenceException()
        {
            int[] arr = null;
            arr.ContinueWith(1).ToArray();
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void EnumerableExtensions_ContinueWith_Params_NullItemsException()
        {
            int[] arr = null;
            Enumerable.Empty<int>().ContinueWith(arr).ToArray();
        }

        [Test]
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

        [Test]
        public void EnumerableExtensions_HasDuplicates()
        {
            var seq = new[] { 1, 2, 3 };
            Rand.ShuffleInPlace(seq);
            Assert.False(seq.HasDuplicates());
            
            seq = new[] { 1, 2, 3, 2 };
            Rand.ShuffleInPlace(seq);
            Assert.True(seq.HasDuplicates());

            seq = new int[0];
            Assert.False(seq.HasDuplicates());
        }


        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void EnumerableExtensions_HasDuplicates_NullSequenceException()
        {
            int[] arr = null;
            arr.HasDuplicates();
        }

        [Test]
        public void EnumerableExtensions_FirstDuplicateOrDefault()
        {
            var seq = new[] { 1, 2, 3 };
            Rand.ShuffleInPlace(seq);
            Assert.AreEqual(default(int), seq.FirstDuplicateOrDefault());
            
            seq = new[] { 1, 2, 3, 2 };
            Rand.ShuffleInPlace(seq);
            Assert.AreEqual(2, seq.FirstDuplicateOrDefault());

            seq = new int[0];
            Assert.AreEqual(default(int), seq.FirstDuplicateOrDefault());
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void EnumerableExtensions_FirstDuplicateOrDefault_NullSequenceException()
        {
            int[] arr = null;
            arr.FirstDuplicateOrDefault();
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void EnumerableExtensions_SequenceInsert_NullSequenceException()
        {
            int[] arr = null;
            arr.SequenceInsert(0, 1).ToArray();
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void EnumerableExtensions_SequenceInsert_NegativeIndexException()
        {
            var seq = new[] { 1, 2 };
            CollectionAssert.AreEqual(new[] { 3, 1, 2 }, seq.SequenceInsert(-1, 3).ToArray());
        }

        [Test]
        public void EnumerableExtensions_AsEnumerable()
        {
            CollectionAssert.AreEqual(new[] { 1 }, 1.AsSequence().ToArray());

            const string nullString = null;
            CollectionAssert.AreEqual(new[] { nullString }, nullString.AsSequence().ToArray());
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void EnumerableExtensions_AtLeast1_NullSequenceException()
        {
            int[] arr = null;

            arr.AtLeast(1);
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void EnumerableExtensions_AtLeast2_NullSequenceException()
        {
            int[] arr = null;

            arr.AtLeast(1, i => true);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void EnumerableExtensions_AtLeast1_NegativeIndexException()
        {
            new[] { 1, 2, 3 }.AtLeast(-1);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void EnumerableExtensions_AtLeast2_NegativeIndexException()
        {
            new[] { 1, 2, 3 }.AtLeast(-1, i => true);
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void EnumerableExtensions_AtLeast2_NullPredicateException()
        {
            new[] { 1, 2, 3 }.AtLeast(-1, null);
        }

        [Test]
        public void EnumerableExtensions_AtLeast1()
        {
            Assert.IsTrue(new[] { 1, 2, 3 }.AtLeast(0));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtLeast(1));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtLeast(2));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtLeast(3));
            Assert.IsFalse(new[] { 1, 2, 3 }.AtLeast(4));
            Assert.IsFalse(new[] { 1, 2, 3 }.AtLeast(5));
        }

        [Test]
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

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void EnumerableExtensions_AtMost1_NullSequenceException()
        {
            int[] arr = null;

            arr.AtMost(1);
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void EnumerableExtensions_AtMost2_NullSequenceException()
        {
            int[] arr = null;

            arr.AtMost(1, i => true);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void EnumerableExtensions_AtMost1_NegativeIndexException()
        {
            new[] { 1, 2, 3 }.AtMost(-1);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void EnumerableExtensions_AtMost2_NegativeIndexException()
        {
            new[] { 1, 2, 3 }.AtMost(-1, i => true);
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void EnumerableExtensions_AtMost2_NullPredicateException()
        {
            new[] { 1, 2, 3 }.AtMost(-1, null);
        }

        [Test]
        public void EnumerableExtensions_AtMost1()
        {
            Assert.IsFalse(new[] { 1, 2, 3 }.AtMost(0));
            Assert.IsFalse(new[] { 1, 2, 3 }.AtMost(1));
            Assert.IsFalse(new[] { 1, 2, 3 }.AtMost(2));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtMost(3));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtMost(4));
            Assert.IsTrue(new[] { 1, 2, 3 }.AtMost(5));
        }

        [Test]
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

        [Test]
        public void EnumerableExtensions_IndexOf1()
        {
            var arr = new[] { 2, 4, 6 };
            Assert.AreEqual(1, arr.IndexOf(4));
            Assert.AreEqual(-1, arr.IndexOf(1));

            var arr2 = new[] { new IntAbs(2), new IntAbs(4), new IntAbs(6) };
            Assert.AreEqual(2, arr2.IndexOf(new IntAbs(-6)));
            Assert.AreEqual(-1, arr2.IndexOf(new IntAbs(2)));
        }

        [Test]
        public void EnumerableExtensions_IndexOf2()
        {
            var arr = new[] { 4, 5, 6, 7 };
            Assert.AreEqual(3, arr.IndexOf(i => i > 6));
            Assert.AreEqual(-1, arr.IndexOf(i => i < 0));
        }

        [Test]
        public void EnumerableExtensions_SelectManyWithSeparator_SingleItem_SingleSeparator()
        {
            var arr = new[] { 2 };
            var sep = new[] { 5 };
            EnumerableAssert.AreEqual(new[] { 2 }, arr.SelectManyWithSeparator(i => new[] { i }, sep));
            EnumerableAssert.AreEqual(new[] { 3, 4 }, arr.SelectManyWithSeparator(i => new[] { i + 1, i + 2 }, sep));
        }

        [Test]
        public void EnumerableExtensions_SelectManyWithSeparator_SingleItem_MultSeparator()
        {
            var arr = new[] { 2 };
            var sep = new[] { 5, 6 };
            EnumerableAssert.AreEqual(new[] { 2 }, arr.SelectManyWithSeparator(i => new[] { i }, sep));
            EnumerableAssert.AreEqual(new[] { 3, 4 }, arr.SelectManyWithSeparator(i => new[] { i + 1, i + 2 }, sep));
        }

        [Test]
        public void EnumerableExtensions_SelectManyWithSeparator_MultItems_SingleSeparator()
        {
            var arr = new[] { 2, 4 };
            var sep = new[] { 5 };
            EnumerableAssert.AreEqual(new[] { 2, 5, 4 }, arr.SelectManyWithSeparator(i => new[] { i }, sep));
            EnumerableAssert.AreEqual(new[] { 3, 4, 5, 5, 6 }, arr.SelectManyWithSeparator(i => new[] { i + 1, i + 2 }, sep));
        }

        [Test]
        public void EnumerableExtensions_SelectManyWithSeparator_MultItems_MultSeparator()
        {
            var arr = new[] { 2, 4 };
            var sep = new[] { 5, 7 };
            EnumerableAssert.AreEqual(new[] { 2, 5, 7, 4 }, arr.SelectManyWithSeparator(i => new[] { i }, sep));
            EnumerableAssert.AreEqual(new[] { 3, 4, 5, 7, 5, 6 }, arr.SelectManyWithSeparator(i => new[] { i + 1, i + 2 }, sep));
        }

        [Test]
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

        [Test]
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

        [Test]
        [Ignore("Тест производительности.")]
        public void BinaryOrderBy_Perfomance()
        {
            const int count = 1000000;
            var list = new List<TestData>(count);
            Enumerable.Range(0, count).ForEach(i => list.Add(new TestData { Bool = Rand.GetRandomBool() }));

            var sw = Stopwatch.StartNew();
            list.BinaryOrderBy(i => i.Bool).ToList();
            Debug.WriteLine("BinaryOrderBy time: " + sw.ElapsedMilliseconds);

            sw = Stopwatch.StartNew();
            list.OrderBy(i => i.Bool).ToList();
            Debug.WriteLine("OrderBy time: " + sw.ElapsedMilliseconds);
        }

        [Test]
        public void BinaryOrderBy([Random(0, 100, 5)] int testDataLength)
        {
            var list = new List<TestData>(testDataLength);
            Enumerable.Range(0, testDataLength).ForEach(i => list.Add(new TestData { Bool = Rand.GetRandomBool() }));

            CheckBinaryOrderBy(list, data => data.Bool);
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void BinaryOrderBy_SourceNull()
        {
            IList<TestData> sources = null;
            sources.OrderBy(i => i.Bool).ToList();
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void BinarOrderBy_SelectorNull()
        {
            var sources = new List<TestData>();
            Func<TestData, bool> selector = null;
            sources.OrderBy(selector).ToList();
        }

        private static void CheckBinaryOrderBy(IEnumerable<TestData> source, Func<TestData, bool> selector)
        {
            var ordered = source.BinaryOrderBy(selector).ToList();
            EnumerableAssert.AreEquivalent(source, ordered, (arg1, arg2) => arg1.Equals(arg2));

            Func<TestData, bool> notSelector = i => !selector(i);
            var falseCount = source.Count(notSelector);
            // вначале должны идти falseCount объектов для которых selector == false (notSelector == true)
            Assert.AreEqual(falseCount, ordered.Take(falseCount).Count(notSelector));
        }

        private sealed class IntAbs
        {
            private readonly int a;
            public IntAbs(int a) { this.a = a; }
            public override bool Equals(object obj) { return ((IntAbs)obj).a == -a; }
            public override int GetHashCode() { return Math.Abs(a).GetHashCode(); }
        }

        private sealed class TestData
        {
            public bool Bool { get; set; }
        }

        internal sealed class RefType
        {
            public readonly int Number;

            public RefType(int number)
            {
                Number = number;
            }
        }

        [Test]
        public void FullOuterJoin_NullArgs()
        {
            IEnumerable<int> nullSeq = null;
            Func<int, int> nullKeySelector = null;

            var notNullSeq = Enumerable.Empty<int>();
            Func<int, int> notNullKeySelector = _ => _;

            Assert.That(() => nullSeq.FullOuterJoin(notNullSeq, notNullKeySelector, notNullKeySelector), Throws.InstanceOf<ArgumentNullException>());
            Assert.That(() => notNullSeq.FullOuterJoin(nullSeq, notNullKeySelector, notNullKeySelector), Throws.InstanceOf<ArgumentNullException>());
            Assert.That(() => notNullSeq.FullOuterJoin(notNullSeq, nullKeySelector, notNullKeySelector), Throws.InstanceOf<ArgumentNullException>());
            Assert.That(() => notNullSeq.FullOuterJoin(notNullSeq, notNullKeySelector, nullKeySelector), Throws.InstanceOf<ArgumentNullException>());
        }

        [Test]
        public void FullOuterJoin()
        {
            var outer = new[]
            {
                new RefType(1),
                new RefType(2),
                new RefType(3),
                new RefType(2)
            };

            var inner = new[]
            {
                new RefType(2),
                new RefType(3),
                new RefType(2),
                new RefType(4)
            };

            var result = outer.FullOuterJoin(inner, _ => _.Number, _ => _.Number).ToList();

            Assert.AreEqual(7, result.Count);

            var empty = Maybe<RefType>.Empty;


            Assert.AreEqual(new Pair<Maybe<RefType>, Maybe<RefType>>(outer[0], empty), result[0]);
            Assert.AreEqual(new Pair<Maybe<RefType>, Maybe<RefType>>(outer[1], inner[0]), result[1]);
            Assert.AreEqual(new Pair<Maybe<RefType>, Maybe<RefType>>(outer[1], inner[2]), result[2]);
            Assert.AreEqual(new Pair<Maybe<RefType>, Maybe<RefType>>(outer[2], inner[1]), result[3]);
            Assert.AreEqual(new Pair<Maybe<RefType>, Maybe<RefType>>(outer[3], inner[0]), result[4]);
            Assert.AreEqual(new Pair<Maybe<RefType>, Maybe<RefType>>(outer[3], inner[2]), result[5]);
            Assert.AreEqual(new Pair<Maybe<RefType>, Maybe<RefType>>(empty, inner[3]), result[6]);
        }

        [Test]
        public void LeftOuterJoin_NullArgs()
        {
            IEnumerable<int> nullSeq = null;
            Func<int, int> nullKeySelector = null;

            var notNullSeq = Enumerable.Empty<int>();
            Func<int, int> notNullKeySelector = _ => _;

            Assert.That(() => nullSeq.LeftOuterJoin(notNullSeq, notNullKeySelector, notNullKeySelector), Throws.InstanceOf<ArgumentNullException>());
            Assert.That(() => notNullSeq.LeftOuterJoin(nullSeq, notNullKeySelector, notNullKeySelector), Throws.InstanceOf<ArgumentNullException>());
            Assert.That(() => notNullSeq.LeftOuterJoin(notNullSeq, nullKeySelector, notNullKeySelector), Throws.InstanceOf<ArgumentNullException>());
            Assert.That(() => notNullSeq.LeftOuterJoin(notNullSeq, notNullKeySelector, nullKeySelector), Throws.InstanceOf<ArgumentNullException>());
        }

        [Test]
        public void LeftOuterJoin()
        {
            var outer = new[]
            {
                new RefType(1),
                new RefType(2),
                new RefType(3),
                new RefType(2)
            };

            var inner = new[]
            {
                new RefType(2),
                new RefType(3),
                new RefType(2),
                new RefType(4)
            };

            var result = outer.LeftOuterJoin(inner, _ => _.Number, _ => _.Number).ToList();

            Assert.AreEqual(6, result.Count);

            var empty = Maybe<RefType>.Empty;


            Assert.AreEqual(new Pair<RefType, Maybe<RefType>>(outer[0], empty), result[0]);
            Assert.AreEqual(new Pair<RefType, Maybe<RefType>>(outer[1], inner[0]), result[1]);
            Assert.AreEqual(new Pair<RefType, Maybe<RefType>>(outer[1], inner[2]), result[2]);
            Assert.AreEqual(new Pair<RefType, Maybe<RefType>>(outer[2], inner[1]), result[3]);
            Assert.AreEqual(new Pair<RefType, Maybe<RefType>>(outer[3], inner[0]), result[4]);
            Assert.AreEqual(new Pair<RefType, Maybe<RefType>>(outer[3], inner[2]), result[5]);
        }

        [Test]
        public void RightOuterJoin_NullArgs()
        {
            IEnumerable<int> nullSeq = null;
            Func<int, int> nullKeySelector = null;

            var notNullSeq = Enumerable.Empty<int>();
            Func<int, int> notNullKeySelector = _ => _;

            Assert.That(() => nullSeq.RightOuterJoin(notNullSeq, notNullKeySelector, notNullKeySelector), Throws.InstanceOf<ArgumentNullException>());
            Assert.That(() => notNullSeq.RightOuterJoin(nullSeq, notNullKeySelector, notNullKeySelector), Throws.InstanceOf<ArgumentNullException>());
            Assert.That(() => notNullSeq.RightOuterJoin(notNullSeq, nullKeySelector, notNullKeySelector), Throws.InstanceOf<ArgumentNullException>());
            Assert.That(() => notNullSeq.RightOuterJoin(notNullSeq, notNullKeySelector, nullKeySelector), Throws.InstanceOf<ArgumentNullException>());
        }

        [Test]
        public void RightOuterJoin()
        {
            var outer = new[]
            {
                new RefType(1),
                new RefType(2),
                new RefType(3),
                new RefType(2)
            };

            var inner = new[]
            {
                new RefType(2),
                new RefType(3),
                new RefType(2),
                new RefType(4)
            };

            var result = outer.RightOuterJoin(inner, _ => _.Number, _ => _.Number).ToList();

            Assert.AreEqual(6, result.Count);

            var empty = Maybe<RefType>.Empty;


            Assert.AreEqual(new Pair<Maybe<RefType>, RefType>(outer[1], inner[0]), result[0]);
            Assert.AreEqual(new Pair<Maybe<RefType>, RefType>(outer[1], inner[2]), result[1]);
            Assert.AreEqual(new Pair<Maybe<RefType>, RefType>(outer[2], inner[1]), result[2]);
            Assert.AreEqual(new Pair<Maybe<RefType>, RefType>(outer[3], inner[0]), result[3]);
            Assert.AreEqual(new Pair<Maybe<RefType>, RefType>(outer[3], inner[2]), result[4]);
            Assert.AreEqual(new Pair<Maybe<RefType>, RefType>(empty, inner[3]), result[5]);
        }
    }
}