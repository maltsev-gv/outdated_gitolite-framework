using System;
using System.Collections.Generic;
using NUnit.Framework;
using Resto.Framework.Common;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Helpers
{
    [TestFixture]
    public class DictionaryHelperTest
    {
        [Test]
        public void DictionaryHelper_Invert()
        {
            var dic = new Dictionary<int, int> { { 1, 2 }, { 2, 3 }, { 4, 5 }, { 6, 7 } };
            EnumerableAssert.AreEqual(new Dictionary<int, int> { { 2, 1 }, { 3, 2 }, { 5, 4 }, { 7, 6 } }, dic.Invert());
        }

        [Test]
        public void DictionaryHelper_AddRange()
        {
            var dic = new Dictionary<int, int>();
            dic.AddRange(new[] { new KeyValuePair<int, int>(1, 1), new KeyValuePair<int, int>(2, 3) });
            EnumerableAssert.AreEqual(new Dictionary<int, int> { { 1, 1 }, { 2, 3 } }, dic);
            dic.AddRange(new[] { new KeyValuePair<int, int>(0, 0) });
            EnumerableAssert.AreEqual(new Dictionary<int, int> { { 1, 1 }, { 2, 3 }, { 0, 0 } }, dic);
        }

        [Test]
        public void DictionaryHelper_Remove()
        {
            var dic = new Dictionary<int, int> { { 0, 0 }, { 1, 2 }, { 3, 5 }, { 8, 6 }, { 9, 0 } };
            dic.Remove(pair => pair.Key == 1);
            EnumerableAssert.AreEqual(new Dictionary<int, int> { { 0, 0 }, { 3, 5 }, { 8, 6 }, { 9, 0 } }, dic);
            dic.Remove(pair => pair.Value == 0);
            EnumerableAssert.AreEqual(new Dictionary<int, int> { { 3, 5 }, { 8, 6 } }, dic);
            dic.Remove(pair => false);
            EnumerableAssert.AreEqual(new Dictionary<int, int> { { 3, 5 }, { 8, 6 } }, dic);
            dic.Remove(pair => true);
            EnumerableAssert.AreEqual(new Dictionary<int, int>(), dic);
        }

        #region TryGetValue
        [Test]
        public void DictionaryHelper_TryGetValue_NullArgGoesToException()
        {
            Dictionary<int, string> nullDict = null;
            var dict = new Dictionary<string, string>{ { "1", "One" } };

            Assert.That(() => nullDict.TryGetValue(42), Throws.Exception.InstanceOf<ArgumentNullException>());
            Assert.That(() => dict.TryGetValue(null), Throws.Exception.InstanceOf<ArgumentNullException>());
        }

        [Test]
        public void DictionaryHelper_TryGetValue()
        {
            var dict = new Dictionary<string, string> { { "1", "One" } };

            var resultWithValue = dict.TryGetValue("1");
            var resultWithoutValue = dict.TryGetValue("42");

            Assert.That(resultWithValue.HasValue);
            Assert.That(resultWithValue.Value, Is.EqualTo("One"));
            Assert.That(resultWithoutValue.IsEmpty);
        }
        #endregion
    }
}