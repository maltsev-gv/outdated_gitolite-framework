using System;
using System.Linq;
using NUnit.Framework;
using Resto.Framework.Common;

namespace Resto.UnitTests.Framework.Common
{
    [TestFixture]
    public sealed class CountingHashSetTest
    {
        [Test]
        public void CtorTest()
        {
            var set = new CountingHashSet<int>(new [] {1, 6, 4, 4, 1, 4});

            CollectionAssert.AreEquivalent(new [] {1, 4 , 6}, set.ToList());
            Assert.AreEqual(2, set.CountOf(1));
            Assert.AreEqual(3, set.CountOf(4));
            Assert.AreEqual(1, set.CountOf(6));
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void CtorExceptionTest()
        {
            new CountingHashSet<int>(null);
        }

        [Test]
        public void AddOneTest()
        {
            var set = new CountingHashSet<int>();

            Assert.AreEqual(1, set.AddOne(4));
            Assert.IsTrue(set.Contains(4));

            Assert.AreEqual(1, set.AddOne(6));
            Assert.IsTrue(set.Contains(6));

            Assert.AreEqual(2, set.AddOne(4));
            Assert.IsTrue(set.Contains(4));
        }

        [Test]
        public void AddTest()
        {
            var set = new CountingHashSet<int>();

            Assert.AreEqual(2, set.Add(4, 2));
            Assert.IsTrue(set.Contains(4));

            Assert.AreEqual(3, set.Add(6, 3));
            Assert.IsTrue(set.Contains(6));

            Assert.AreEqual(7, set.Add(4, 5));
            Assert.IsTrue(set.Contains(4));
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void AddExceptionTest()
        {
            new CountingHashSet<int>().Add(4, 0);
        }

        [Test]
        public void RemoveOneTest()
        {
            var set = new CountingHashSet<int>(new [] {3, 3, 3});

            Assert.AreEqual(2, set.RemoveOne(3));
            Assert.AreEqual(1, set.RemoveOne(3));
            Assert.AreEqual(0, set.RemoveOne(3));
        }

        [Test]
        [ExpectedException(typeof(ArgumentException))]
        public void RemoveOneExceptionTest()
        {
            new CountingHashSet<int>().RemoveOne(1);
        }

        [Test]
        public void RemoveTest()
        {
            var set = new CountingHashSet<int>(new[] { 3, 3, 3 });

            Assert.AreEqual(1, set.Remove(3, 2));
            Assert.AreEqual(0, set.Remove(3, 1));
        }

        [Test]
        [ExpectedException(typeof(ArgumentException))]
        public void RemoveInvalidItemExceptionTest()
        {
            new CountingHashSet<int>(new[] { 3, 3, 3 }).Remove(1, 4);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void RemoveInvalidCountExceptionTest()
        {
            new CountingHashSet<int>(new[] { 3, 3, 3 }).Remove(3, 0);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void RemoveTooBigCountExceptionTest()
        {
            new CountingHashSet<int>(new[] { 3, 3, 3 }).Remove(3, 10);
        }

        [Test]
        public void CountOfTest()
        {
            var set = new CountingHashSet<int>();

            Assert.AreEqual(0, set.CountOf(1));

            set.AddOne(1);
            Assert.AreEqual(1, set.CountOf(1));

            set.Add(1);
            Assert.AreEqual(2, set.CountOf(1));
        }
    }
}
