using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.Framework.Common;

namespace Resto.UnitTests.Framework.Common
{
    [TestClass]
    public class StringExtensionsTest
    {
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void StringExtensions_Join_NullSequence()
        {
            IEnumerable<string> seq = null;
            seq.Join(", ");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void StringExtensions_Join_NullSeparator()
        {
            new[] { "" }.Join(null);
        }

        [TestMethod]
        public void StringExtensions_Join_EmptySequence()
        {
            Assert.AreEqual("", Enumerable.Empty<string>().Join(", "));
        }

        [TestMethod]
        public void StringExtensions_Join_EmptySeparator()
        {
            Assert.AreEqual("OneTwo", new[]{"One", "Two"}.Join(""));
        }

        [TestMethod]
        public void StringExtensions_Join_SequenceWithSingleElement()
        {
            Assert.AreEqual("One", new []{"One"}.Join(", "));
        }

        [TestMethod]
        public void StringExtensions_Join()
        {
            Assert.AreEqual("One, Two, Three", new[]{"One", "Two", "Three"}.Join(", "));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void StringExtensions_Capitalize_NullString()
        {
            string str = null;
            str.Capitalize();
        }

        [TestMethod]
        public void StringExtensions_Capitalize_EmptyString()
        {
            Assert.AreEqual("", "".Capitalize());
        }

        [TestMethod]
        public void StringExtensions_Capitalize_OneWord()
        {
            Assert.AreEqual("One", "oNe".Capitalize());
        }

        [TestMethod]
        public void StringExtensions_Capitalize_FewWords()
        {
            Assert.AreEqual("Hello, world!", "heLLo, WORLd!".Capitalize());
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void StringExtensions_CapitalizeWords_NullString()
        {
            string str = null;
            str.CapitalizeWords();
        }

        [TestMethod]
        public void StringExtensions_CapitalizeWords_EmptyString()
        {
            Assert.AreEqual("", "".CapitalizeWords());
        }

        [TestMethod]
        public void StringExtensions_CapitalizeWords_OneWord()
        {
            Assert.AreEqual("One", "oNe".CapitalizeWords());
        }

        [TestMethod]
        public void StringExtensions_CapitalizeWords_FewWords()
        {
            Assert.AreEqual("Hello, World!", "heLLo, WORLd!".CapitalizeWords());
        }
    }
}
