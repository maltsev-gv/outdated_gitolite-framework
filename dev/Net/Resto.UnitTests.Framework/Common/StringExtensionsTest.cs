using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Resto.Framework.Common;

namespace Resto.UnitTests.Framework.Common
{
    [TestFixture]
    public class StringExtensionsTest
    {
        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void StringExtensions_Join_NullSequence()
        {
            IEnumerable<string> seq = null;
            seq.Join(", ");
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void StringExtensions_Join_NullSeparator()
        {
            new[] { "" }.Join(null);
        }

        [Test]
        public void StringExtensions_Join_EmptySequence()
        {
            Assert.AreEqual("", Enumerable.Empty<string>().Join(", "));
        }

        [Test]
        public void StringExtensions_Join_EmptySeparator()
        {
            Assert.AreEqual("OneTwo", new[]{"One", "Two"}.Join(""));
        }

        [Test]
        public void StringExtensions_Join_SequenceWithSingleElement()
        {
            Assert.AreEqual("One", new []{"One"}.Join(", "));
        }

        [Test]
        public void StringExtensions_Join()
        {
            Assert.AreEqual("One, Two, Three", new[]{"One", "Two", "Three"}.Join(", "));
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void StringExtensions_Capitalize_NullString()
        {
            string str = null;
            str.Capitalize();
        }

        [Test]
        public void StringExtensions_Capitalize_EmptyString()
        {
            Assert.AreEqual("", "".Capitalize());
        }

        [Test]
        public void StringExtensions_Capitalize_OneWord()
        {
            Assert.AreEqual("ONe", "oNe".Capitalize());
        }

        [Test]
        public void StringExtensions_Capitalize_FewWords()
        {
            Assert.AreEqual("HeLLo, WORLd!", "heLLo, WORLd!".Capitalize());
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void StringExtensions_CapitalizeWords_NullString()
        {
            string str = null;
            str.CapitalizeWords();
        }

        [Test]
        public void StringExtensions_CapitalizeWords_EmptyString()
        {
            Assert.AreEqual("", "".CapitalizeWords());
        }

        [Test]
        public void StringExtensions_CapitalizeWords_OneWord()
        {
            Assert.AreEqual("ONe", "oNe".CapitalizeWords());
        }

        [Test]
        public void StringExtensions_CapitalizeWords_FewWords()
        {
            Assert.AreEqual("HeLLo, WORLd!", "heLLo, WORLd!".CapitalizeWords());
        }
    }
}
