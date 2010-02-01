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
        public void StringExtensions_Join1_NullSequence()
        {
            IEnumerable<string> seq = null;
            seq.Join(", ");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void StringExtensions_Join1_NullSeparator()
        {
            new[] { "" }.Join(null);
        }

        [TestMethod]
        public void StringExtensions_Join1_EmptySequence()
        {
            Assert.AreEqual("", Enumerable.Empty<string>().Join(", "));
        }

        [TestMethod]
        public void StringExtensions_Join1_EmptySeparator()
        {
            Assert.AreEqual("OneTwo", new[]{"One", "Two"}.Join(""));
        }

        [TestMethod]
        public void StringExtensions_Join1_SequenceWithSingleElement()
        {
            Assert.AreEqual("One", new []{"One"}.Join(", "));
        }

        [TestMethod]
        public void StringExtensions_Join1()
        {
            Assert.AreEqual("One, Two, Three", new[]{"One", "Two", "Three"}.Join(", "));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void StringExtensions_Join2_NullSequence()
        {
            IEnumerable<string> seq = null;
            seq.Join(", ", s => s);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void StringExtensions_Join2_NullSeparator()
        {
            new[] { "" }.Join(null, s => s);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void StringExtensions_Join2_NullSelector()
        {
            new[] { "One", "Two" }.Join("", null);
        }

        [TestMethod]
        public void StringExtensions_Join2_EmptySequence()
        {
            Assert.AreEqual("", Enumerable.Empty<int>().Join(", ", i => i.ToString()));
        }

        [TestMethod]
        public void StringExtensions_Join2_EmptySeparator()
        {
            Assert.AreEqual("12", new[] { 1, 2 }.Join("", i => i.ToString()));
        }

        [TestMethod]
        public void StringExtensions_Join2_SequenceWithSingleElement()
        {
            Assert.AreEqual("1", new[] { 1 }.Join(", ", i => i.ToString()));
        }

        [TestMethod]
        public void StringExtensions_Join2()
        {
            Assert.AreEqual("1, 2, 3", new[] { 1, 2, 3 }.Join(", ", i => i.ToString()));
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
