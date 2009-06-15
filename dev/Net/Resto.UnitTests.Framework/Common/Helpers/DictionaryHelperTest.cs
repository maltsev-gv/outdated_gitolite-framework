using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.Framework.Common;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Helpers
{
    [TestClass]
    public class DictionaryHelperTest
    {
        [TestMethod]
        public void DictionaryHelper_Invert()
        {
            var dic = new Dictionary<int, int> { { 1, 2 }, { 2, 3 }, { 4, 5 }, { 6, 7 } };
            EnumerableAssert.AreEqual(new Dictionary<int, int> { { 2, 1 }, { 3, 2 }, { 5, 4 }, { 7, 6 } }, dic.Invert());
        }

        [TestMethod]
        public void DictionaryHelper_AddRange()
        {
            var dic = new Dictionary<int, int>();
            dic.AddRange(new[] { new KeyValuePair<int, int>(1, 1), new KeyValuePair<int, int>(2, 3) });
            EnumerableAssert.AreEqual(new Dictionary<int, int> { { 1, 1 }, { 2, 3 } }, dic);
            dic.AddRange(new[] { new KeyValuePair<int, int>(0, 0) });
            EnumerableAssert.AreEqual(new Dictionary<int, int> { { 1, 1 }, { 2, 3 }, { 0, 0 } }, dic);
        }

        [TestMethod]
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
    }
}
