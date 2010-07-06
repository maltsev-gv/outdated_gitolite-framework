using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.Framework.Common;

namespace Resto.UnitTests.Framework.Common
{
    [TestClass]
    public sealed class ValueWithCountTest
    {
        [TestMethod]
        public void ConstructorsTest()
        {
            var val = new ValueWithCount<string>("foo");
            Assert.AreEqual("foo", val.Value);
            Assert.AreEqual(1, val.Count);

            val = new ValueWithCount<string>("bar", 7);
            Assert.AreEqual("bar", val.Value);
            Assert.AreEqual(7, val.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void ConstructorExceptionTest()
        {
            new ValueWithCount<string>("foo", 0);
        }

        [TestMethod]
        public void IncreaseDecreaseTest()
        {
            var val = new ValueWithCount<string>("foo");

            val.Increase(4);
            Assert.AreEqual(5, val.Count);

            val.Decrease(3);
            Assert.AreEqual(2, val.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void DecreaseExceptionTest()
        {
            var val = new ValueWithCount<string>("foo");
            val.Decrease(1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void IncreaseExceptionTest()
        {
            var val = new ValueWithCount<string>("foo");
            val.Increase(0);
        }
    }

    [TestClass]
    public sealed class CountingDictionaryTest
    {
        [TestMethod]
        public void AddOneTest()
        {
            var dict = new CountingDictionary<string, string>();

            Assert.AreEqual(1, dict.AddOne("five", "FIVE"));
            var val = dict["five"];
            Assert.AreEqual("FIVE", val.Value);
            Assert.AreEqual(1, val.Count);

            Assert.AreEqual(2, dict.AddOne("five", "FIVE"));
            val = dict["five"];
            Assert.AreEqual("FIVE", val.Value);
            Assert.AreEqual(2, val.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void AddOneKeyExistsException()
        {
            var dict = new CountingDictionary<string, string>();
            dict.AddOne("five", "FIVE");
            dict.AddOne("five", "FOUR");
        }

        [TestMethod]
        public void AddManyTest()
        {
            var dict = new CountingDictionary<string, string>();

            Assert.AreEqual(3, dict.Add("five", "FIVE", 3));
            var val = dict["five"];
            Assert.AreEqual("FIVE", val.Value);
            Assert.AreEqual(3, val.Count);

            Assert.AreEqual(12, dict.Add("five", "FIVE", 9));
            val = dict["five"];
            Assert.AreEqual("FIVE", val.Value);
            Assert.AreEqual(12, val.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void AddManyKeyExistsException()
        {
            new CountingDictionary<string, string> {{"five", "FIVE", 1}, {"five", "FOUR", 2}};
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void AddManyInvalidCountExceptionTest()
        {
             new CountingDictionary<string, int>().Add("", 1, 0);
        }

        [TestMethod]
        public void ValuesCountTest()
        {
            var dict = new CountingDictionary<string, int> {{"foo", 1, 1}};
            Assert.AreEqual(1, dict.ValuesCount("foo"));

            dict.Add("foo", 1, 4);
            Assert.AreEqual(5, dict.ValuesCount("foo"));
            Assert.AreEqual(0, dict.ValuesCount("bar"));
        }

        [TestMethod]
        public void RemoveOneTest()
        {
            var dict = new CountingDictionary<string, string> {{"five", "FIVE", 2}};

            Assert.AreEqual(1, dict.RemoveOne("five"));
            Assert.AreEqual(1, dict["five"].Count);

            Assert.AreEqual(0, dict.RemoveOne("five"));
            Assert.AreEqual(0, dict.ValuesCount("five"));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void RemoveOneKeyNotExistsExceptionTest()
        {
            new CountingDictionary<string, int>().RemoveOne("");
        }

        [TestMethod]
        public void RemoveManyTest()
        {
            var dict = new CountingDictionary<string, string> {{"five", "FIVE", 7}};

            Assert.AreEqual(3, dict.Remove("five", 4));
            Assert.AreEqual(3, dict["five"].Count);

            Assert.AreEqual(0, dict.Remove("five", 3));
            Assert.AreEqual(0, dict.ValuesCount("five"));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void RemoveManyKeyNotExistsExceptionTest()
        {
            new CountingDictionary<string, int>().Remove("", 2);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void RemoveManyZeroCountExceptionTest()
        {
            var dict = new CountingDictionary<string, string> {{"five", "FIVE", 7}};

            dict.Remove("five", 0);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void RemoveManyInvalidCountExceptionTest()
        {
            var dict = new CountingDictionary<string, string> {{"five", "FIVE", 2}};

            dict.Remove("five", 9);
        }

        [TestMethod]
        public void GetTest()
        {
            var dict = new CountingDictionary<string, string> {{"five", "FIVE", 2}};

            Assert.AreEqual("FIVE", dict.Get("five"));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetKeyNotExistsExceptionTest()
        {
            new CountingDictionary<string, int>().Get("");
        }
    }

    [TestClass]
    public sealed class CountingMultiDictionaryTest
    {
        [TestMethod]
        public void AddOneTest()
        {
            var dict = new CountingMultiDictionary<string, string>();

            Assert.AreEqual(1, dict.AddOne("five", "FIVE"));
            var val = dict["five"];
            Assert.AreEqual(1, val.Count);
            Assert.AreEqual("FIVE", val.Single().Value);
            Assert.AreEqual(1, val.Single().Count);

            Assert.AreEqual(2, dict.AddOne("five", "FIVE"));
            val = dict["five"];
            Assert.AreEqual(1, val.Count);
            Assert.AreEqual("FIVE", val.Single().Value);
            Assert.AreEqual(2, val.Single().Count);

            Assert.AreEqual(1, dict.AddOne("five", "пять"));
            val = dict["five"];
            Assert.AreEqual(2, val.Count);
            CollectionAssert.AreEquivalent(
                new[] { new ValueWithCount<string>("FIVE", 2), new ValueWithCount<string>("пять", 1) },
                val.ToList());
        }

        [TestMethod]
        public void AddManyTest()
        {
            var dict = new CountingMultiDictionary<string, string>();

            Assert.AreEqual(3, dict.Add("five", "FIVE", 3));
            var val = dict["five"];
            Assert.AreEqual(1, val.Count);
            Assert.AreEqual("FIVE", val.Single().Value);
            Assert.AreEqual(3, val.Single().Count);

            Assert.AreEqual(12, dict.Add("five", "FIVE", 9));
            val = dict["five"];
            Assert.AreEqual(1, val.Count);
            Assert.AreEqual("FIVE", val.Single().Value);
            Assert.AreEqual(12, val.Single().Count);

            Assert.AreEqual(7, dict.Add("five", "пять", 7));
            val = dict["five"];
            Assert.AreEqual(2, val.Count);
            CollectionAssert.AreEquivalent(
                new[] { new ValueWithCount<string>("FIVE", 12), new ValueWithCount<string>("пять", 7) },
                val.ToList());
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void AddManyInvalidCountExceptionTest()
        {
            new CountingMultiDictionary<string, int>().Add("", 1, 0);
        }

        [TestMethod]
        public void ValuesCountTest()
        {
            var dict = new CountingMultiDictionary<string, string> {{"foo", "FOO", 1}};

            Assert.AreEqual(1, dict.ValuesCount("foo", "FOO"));

            dict.Add("foo", "FOO", 4);
            Assert.AreEqual(5, dict.ValuesCount("foo", "FOO"));
            Assert.AreEqual(0, dict.ValuesCount("foo", "BAR"));
            Assert.AreEqual(0, dict.ValuesCount("bar", "FOO"));
            Assert.AreEqual(0, dict.ValuesCount("bar", "BAR"));
        }

        [TestMethod]
        public void RemoveOneTest()
        {
            var dict = new CountingMultiDictionary<string, string> {{"five", "FIVE", 2}};

            Assert.AreEqual(1, dict.RemoveOne("five", "FIVE"));
            Assert.AreEqual(1, dict["five"].Single().Count);

            Assert.AreEqual(0, dict.RemoveOne("five", "FIVE"));
            Assert.AreEqual(0, dict.ValuesCount("five", "FIVE"));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void RemoveOneKeyNotExistsExceptionTest()
        {
            new CountingMultiDictionary<string, int>().RemoveOne("", 4);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void RemoveOneKeyExistsValueNotPresentExceptionTest()
        {
            new CountingMultiDictionary<string, string> {{"five", "FIVE", 1}}.RemoveOne("five", "пять");
        }

        [TestMethod]
        public void RemoveManyTest()
        {
            var dict = new CountingMultiDictionary<string, string> {{"five", "FIVE", 7}};

            Assert.AreEqual(3, dict.Remove("five", "FIVE", 4));
            Assert.AreEqual(3, dict["five"].Single().Count);

            Assert.AreEqual(0, dict.Remove("five", "FIVE", 3));
            Assert.AreEqual(0, dict.ValuesCount("five", "FIVE"));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void RemoveManyKeyNotExistsExceptionTest()
        {
            new CountingMultiDictionary<string, string>().Remove("", "", 2);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void RemoveManyKeyExistsValueNotPresentExceptionTest()
        {
            new CountingMultiDictionary<string, string> {{"five", "FIVE", 1}}.Remove("five", "пять", 2);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void RemoveManyZeroCountExceptionTest()
        {
            new CountingMultiDictionary<string, string> {{"five", "FIVE", 7}}.Remove("five", "FIVE", 0);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void RemoveManyInvalidCountExceptionTest()
        {
            new CountingMultiDictionary<string, string> {{"five", "FIVE", 2}}.Remove("five", "FIVE", 9);
        }

        [TestMethod]
        public void GetTest()
        {
            var dict = new CountingMultiDictionary<string, string> {{"five", "FIVE", 2}};
            Assert.AreEqual("FIVE", dict.Get("five").Single());

            dict.AddOne("five", "пять");
            CollectionAssert.AreEquivalent(new []{"FIVE", "пять"}, dict.Get("five").ToList());
        }

        [TestMethod]
        public void GetKeyNotExistsTest()
        {
            var dict = new CountingMultiDictionary<string, int>();
            Assert.AreEqual(0, dict.Get("").Count);
        }
    }
}
