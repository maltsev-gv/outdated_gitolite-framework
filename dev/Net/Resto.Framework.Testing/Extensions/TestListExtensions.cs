using System;
using System.ComponentModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.Framework.Common;

namespace Resto.Framework.Testing.Extensions
{
    [TestClass]
    public class TestListExtensions
    {
        [TestMethod]
        public void TestRemoveAllFromBindingList()
        {
            var list = new BindingList<String> { "1", "2", "2", "3" };

            Assert.AreEqual(4, list.Count);

            list.RemoveAll(s => s == "2");

            Assert.AreEqual(2, list.Count);
            Assert.AreEqual("1", list[0]);
            Assert.AreEqual("3", list[1]);
        }

    }
}
