using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.Framework.Common;

namespace Resto.UnitTests.Framework.Common
{
    [TestClass]
    public sealed class CountingHashSetTest
    {
        [TestMethod]
        public void CtorTest()
        {
            var set = new CountingHashSet<int>(new [] {1, 6, 4, 4, 1, 4});

            CollectionAssert.AreEquivalent(new [] {1, 4 , 6}, set.ToList());
            Assert.AreEqual(2, set.CountOf(1));
            Assert.AreEqual(3, set.CountOf(4));
            Assert.AreEqual(1, set.CountOf(6));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void CtorExceptionTest()
        {
            new CountingHashSet<int>(null);
        }

        [TestMethod]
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

        [TestMethod]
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

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void AddExceptionTest()
        {
            new CountingHashSet<int>().Add(4, 0);
        }

        [TestMethod]
        public void RemoveOneTest()
        {
            var set = new CountingHashSet<int>(new [] {3, 3, 3});

            Assert.AreEqual(2, set.RemoveOne(3));
            Assert.AreEqual(1, set.RemoveOne(3));
            Assert.AreEqual(0, set.RemoveOne(3));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void RemoveOneExceptionTest()
        {
            new CountingHashSet<int>().RemoveOne(1);
        }

        [TestMethod]
        public void RemoveTest()
        {
            var set = new CountingHashSet<int>(new[] { 3, 3, 3 });

            Assert.AreEqual(1, set.Remove(3, 2));
            Assert.AreEqual(0, set.Remove(3, 1));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void RemoveInvalidItemExceptionTest()
        {
            new CountingHashSet<int>(new[] { 3, 3, 3 }).Remove(1, 4);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void RemoveInvalidCountExceptionTest()
        {
            new CountingHashSet<int>(new[] { 3, 3, 3 }).Remove(3, 0);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void RemoveTooBigCountExceptionTest()
        {
            new CountingHashSet<int>(new[] { 3, 3, 3 }).Remove(3, 10);
        }

        [TestMethod]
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
