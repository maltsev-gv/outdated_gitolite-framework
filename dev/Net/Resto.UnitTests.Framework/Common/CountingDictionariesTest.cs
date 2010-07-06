using System;
using System.Linq;
using NUnit.Framework;
using Resto.Framework.Common;

namespace Resto.UnitTests.Framework.Common
{
    [TestFixture]
    public sealed class ValueWithCountTest
    {
        [Test]
        public void ConstructorsTest()
        {
            var val = new ValueWithCount<string>("foo");
            Assert.AreEqual("foo", val.Value);
            Assert.AreEqual(1, val.Count);

            val = new ValueWithCount<string>("bar", 7);
            Assert.AreEqual("bar", val.Value);
            Assert.AreEqual(7, val.Count);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void ConstructorExceptionTest()
        {
            new ValueWithCount<string>("foo", 0);
        }

        [Test]
        public void IncreaseDecreaseTest()
        {
            var val = new ValueWithCount<string>("foo");

            val.Increase(4);
            Assert.AreEqual(5, val.Count);

            val.Decrease(3);
            Assert.AreEqual(2, val.Count);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void DecreaseExceptionTest()
        {
            var val = new ValueWithCount<string>("foo");
            val.Decrease(1);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void IncreaseExceptionTest()
        {
            var val = new ValueWithCount<string>("foo");
            val.Increase(0);
        }
    }

    [TestFixture]
    public sealed class CountingDictionaryTest
    {
        [Test]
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

        [Test]
        [ExpectedException(typeof(ArgumentException))]
        public void AddOneKeyExistsException()
        {
            var dict = new CountingDictionary<string, string>();
            dict.AddOne("five", "FIVE");
            dict.AddOne("five", "FOUR");
        }

        [Test]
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

        [Test]
        [ExpectedException(typeof(ArgumentException))]
        public void AddManyKeyExistsException()
        {
            new CountingDictionary<string, string> {{"five", "FIVE", 1}, {"five", "FOUR", 2}};
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void AddManyInvalidCountExceptionTest()
        {
             new CountingDictionary<string, int>().Add("", 1, 0);
        }

        [Test]
        public void ValuesCountTest()
        {
            var dict = new CountingDictionary<string, int> {{"foo", 1, 1}};
            Assert.AreEqual(1, dict.ValuesCount("foo"));

            dict.Add("foo", 1, 4);
            Assert.AreEqual(5, dict.ValuesCount("foo"));
            Assert.AreEqual(0, dict.ValuesCount("bar"));
        }

        [Test]
        public void RemoveOneTest()
        {
            var dict = new CountingDictionary<string, string> {{"five", "FIVE", 2}};

            Assert.AreEqual(1, dict.RemoveOne("five"));
            Assert.AreEqual(1, dict["five"].Count);

            Assert.AreEqual(0, dict.RemoveOne("five"));
            Assert.AreEqual(0, dict.ValuesCount("five"));
        }

        [Test]
        [ExpectedException(typeof(ArgumentException))]
        public void RemoveOneKeyNotExistsExceptionTest()
        {
            new CountingDictionary<string, int>().RemoveOne("");
        }

        [Test]
        public void RemoveManyTest()
        {
            var dict = new CountingDictionary<string, string> {{"five", "FIVE", 7}};

            Assert.AreEqual(3, dict.Remove("five", 4));
            Assert.AreEqual(3, dict["five"].Count);

            Assert.AreEqual(0, dict.Remove("five", 3));
            Assert.AreEqual(0, dict.ValuesCount("five"));
        }

        [Test]
        [ExpectedException(typeof(ArgumentException))]
        public void RemoveManyKeyNotExistsExceptionTest()
        {
            new CountingDictionary<string, int>().Remove("", 2);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void RemoveManyZeroCountExceptionTest()
        {
            var dict = new CountingDictionary<string, string> {{"five", "FIVE", 7}};

            dict.Remove("five", 0);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void RemoveManyInvalidCountExceptionTest()
        {
            var dict = new CountingDictionary<string, string> {{"five", "FIVE", 2}};

            dict.Remove("five", 9);
        }

        [Test]
        public void GetTest()
        {
            var dict = new CountingDictionary<string, string> {{"five", "FIVE", 2}};

            Assert.AreEqual("FIVE", dict.Get("five"));
        }

        [Test]
        [ExpectedException(typeof(ArgumentException))]
        public void GetKeyNotExistsExceptionTest()
        {
            new CountingDictionary<string, int>().Get("");
        }
    }

    [TestFixture]
    public sealed class CountingMultiDictionaryTest
    {
        [Test]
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

        [Test]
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

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void AddManyInvalidCountExceptionTest()
        {
            new CountingMultiDictionary<string, int>().Add("", 1, 0);
        }

        [Test]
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

        [Test]
        public void RemoveOneTest()
        {
            var dict = new CountingMultiDictionary<string, string> {{"five", "FIVE", 2}};

            Assert.AreEqual(1, dict.RemoveOne("five", "FIVE"));
            Assert.AreEqual(1, dict["five"].Single().Count);

            Assert.AreEqual(0, dict.RemoveOne("five", "FIVE"));
            Assert.AreEqual(0, dict.ValuesCount("five", "FIVE"));
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void RemoveOneKeyNotExistsExceptionTest()
        {
            new CountingMultiDictionary<string, int>().RemoveOne("", 4);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void RemoveOneKeyExistsValueNotPresentExceptionTest()
        {
            new CountingMultiDictionary<string, string> {{"five", "FIVE", 1}}.RemoveOne("five", "пять");
        }

        [Test]
        public void RemoveManyTest()
        {
            var dict = new CountingMultiDictionary<string, string> {{"five", "FIVE", 7}};

            Assert.AreEqual(3, dict.Remove("five", "FIVE", 4));
            Assert.AreEqual(3, dict["five"].Single().Count);

            Assert.AreEqual(0, dict.Remove("five", "FIVE", 3));
            Assert.AreEqual(0, dict.ValuesCount("five", "FIVE"));
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void RemoveManyKeyNotExistsExceptionTest()
        {
            new CountingMultiDictionary<string, string>().Remove("", "", 2);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void RemoveManyKeyExistsValueNotPresentExceptionTest()
        {
            new CountingMultiDictionary<string, string> {{"five", "FIVE", 1}}.Remove("five", "пять", 2);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void RemoveManyZeroCountExceptionTest()
        {
            new CountingMultiDictionary<string, string> {{"five", "FIVE", 7}}.Remove("five", "FIVE", 0);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void RemoveManyInvalidCountExceptionTest()
        {
            new CountingMultiDictionary<string, string> {{"five", "FIVE", 2}}.Remove("five", "FIVE", 9);
        }

        [Test]
        public void GetTest()
        {
            var dict = new CountingMultiDictionary<string, string> {{"five", "FIVE", 2}};
            Assert.AreEqual("FIVE", dict.Get("five").Single());

            dict.AddOne("five", "пять");
            CollectionAssert.AreEquivalent(new []{"FIVE", "пять"}, dict.Get("five").ToList());
        }

        [Test]
        public void GetKeyNotExistsTest()
        {
            var dict = new CountingMultiDictionary<string, int>();
            Assert.AreEqual(0, dict.Get("").Count);
        }
    }
}
