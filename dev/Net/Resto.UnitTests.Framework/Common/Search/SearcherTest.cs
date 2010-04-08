using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.Framework.Common;
using Resto.Framework.Common.Search;
using Resto.Framework.Testing;
using Resto.Framework.Testing.Aspects;
using Resto.Framework.Testing.MoqExtensions;

namespace Resto.UnitTests.Framework.Common.Search
{
    [TestClass]
    [UnityFactoryMock(typeof(ILogFactory))]
    public class SearcherTest : TestBase
    {
        protected override void TestInitialize()
        {
            LogFactory.Instance.MoqExpectGetLogger(typeof(SearcherAlgorithm<Obj>));
        }

        [TestMethod]
        public void Searcher_Check_StringInclude()
        {
            var obj = new Obj { Name = "abcde", Sub = new Obj { Name = "zxcvb" } };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Sub.Name, SearcherPropertyMode.StringInclude)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Check(obj, alg, "abc"));
            Assert.IsTrue(searcher.Check(obj, alg, "abcde"));
            Assert.IsFalse(searcher.Check(obj, alg, "dfe"));
            Assert.IsTrue(searcher.Check(obj, alg, "cv"));
            Assert.IsFalse(searcher.Check(obj, alg, "xz"));
            Assert.IsFalse(searcher.Check(obj, alg, ""));
        }

        [TestMethod]
        public void Searcher_Check_StringStartWith()
        {
            var obj = new Obj { Name = "abcde", Sub = new Obj { Name = "zxcvb" } };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringStartsWith)
                .AddProperty(o => o.Sub.Name, SearcherPropertyMode.StringStartsWith)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Check(obj, alg, "abc"));
            Assert.IsTrue(searcher.Check(obj, alg, "abcde"));
            Assert.IsFalse(searcher.Check(obj, alg, "dfe"));
            Assert.IsFalse(searcher.Check(obj, alg, "cv"));
            Assert.IsFalse(searcher.Check(obj, alg, "xz"));
            Assert.IsFalse(searcher.Check(obj, alg, ""));
            Assert.IsTrue(searcher.Check(obj, alg, "z"));
        }

        [TestMethod]
        public void Searcher_Check_StringInclude_MultNeedles()
        {
            var obj = new Obj { Name = "abcde", Sub = new Obj { Name = "zxcvb" } };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Sub.Name, SearcherPropertyMode.StringInclude)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Check(obj, alg, "abc cd"));
            Assert.IsTrue(searcher.Check(obj, alg, "de zx a"));
            Assert.IsFalse(searcher.Check(obj, alg, "a ez"));
            Assert.IsFalse(searcher.Check(obj, alg, ""));
        }

        [TestMethod]
        public void Searcher_Check_StringInclude_ListProperty()
        {
            var obj = new Obj { NameList = new List<string> { "abc", "def", "ghi", "cb", "fg" } };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.NameList, SearcherPropertyMode.StringInclude | SearcherPropertyMode.List)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Check(obj, alg, "abc"));
            Assert.IsTrue(searcher.Check(obj, alg, "fg"));
            Assert.IsTrue(searcher.Check(obj, alg, "abc def"));
            Assert.IsFalse(searcher.Check(obj, alg, "abcdef"));
            Assert.IsFalse(searcher.Check(obj, alg, "fg z"));
        }

        [TestMethod]
        public void Searcher_CheckMatch_StringInclude_SingleProperty()
        {
            var obj = new Obj { Name = "abc", Name1 = "cde", Name2 = "xyz" };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude, "1: {0}")
                .AddProperty(o => o.Name1, SearcherPropertyMode.StringInclude, "2: {0}")
                .AddProperty(o => o.Name2, SearcherPropertyMode.StringInclude)
                .Compile();
            var searcher = new Searcher<Obj>();
            var m1 = searcher.CheckMatch(obj, alg, "bc");
            Assert.IsTrue(m1.IsMatched);
            Assert.AreEqual(obj, m1.Object);
            EnumerableAssert.AreEqual(new[] { "abc" }, m1.Matches.Select(m => m.MatchedValue));
            EnumerableAssert.AreEqual(new[] { "1: abc" }, m1.Matches.Select(m => m.FormattedValue));
            var m2 = searcher.CheckMatch(obj, alg, "cde");
            Assert.IsTrue(m2.IsMatched);
            Assert.AreEqual(obj, m2.Object);
            EnumerableAssert.AreEqual(new[] { "cde" }, m2.Matches.Select(m => m.MatchedValue));
            EnumerableAssert.AreEqual(new[] { "2: cde" }, m2.Matches.Select(m => m.FormattedValue));
            var m3 = searcher.CheckMatch(obj, alg, "c");
            Assert.IsTrue(m3.IsMatched);
            Assert.AreEqual(obj, m3.Object);
            EnumerableAssert.AreEqual(new[] { "abc", "cde" }, m3.Matches.Select(m => m.MatchedValue));
            EnumerableAssert.AreEqual(new[] { "1: abc", "2: cde" }, m3.Matches.Select(m => m.FormattedValue));
            var m4 = searcher.CheckMatch(obj, alg, "y");
            Assert.IsTrue(m4.IsMatched);
            Assert.AreEqual(obj, m4.Object);
            EnumerableAssert.AreEqual(new[] { "xyz" }, m4.Matches.Select(m => m.MatchedValue));
            EnumerableAssert.AreEqual(new[] { "xyz" }, m4.Matches.Select(m => m.FormattedValue));
            var m5 = searcher.CheckMatch(obj, alg, "a b c d e z");
            Assert.IsTrue(m5.IsMatched);
            Assert.AreEqual(obj, m5.Object);
            EnumerableAssert.AreEqual(new[] { "abc", "cde", "xyz" }, m5.Matches.Select(m => m.MatchedValue));
            EnumerableAssert.AreEqual(new[] { "1: abc", "2: cde", "xyz" }, m5.Matches.Select(m => m.FormattedValue));
            var m6 = searcher.CheckMatch(obj, alg, "q");
            Assert.IsFalse(m6.IsMatched);
            Assert.AreEqual(obj, m6.Object);
            var m7 = searcher.CheckMatch(obj, alg, "a q");
            Assert.IsFalse(m7.IsMatched);
            Assert.AreEqual(obj, m7.Object);
        }

        [TestMethod]
        public void Searcher_CheckMatch_StringInclude_ListProperty()
        {
            var obj = new Obj
            {
                NameList = new List<string> { "abc", "cde", "xyz" },
                NameList1 = new List<string> { "fgh", "hija" },
                NameList2 = new List<string> { "z" }
            };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.NameList, SearcherPropertyMode.StringInclude | SearcherPropertyMode.List, "1: {0}")
                .AddProperty(o => o.NameList1, SearcherPropertyMode.StringInclude | SearcherPropertyMode.List, "2: {0}")
                .AddProperty(o => o.NameList2, SearcherPropertyMode.StringInclude | SearcherPropertyMode.List)
                .Compile();
            var searcher = new Searcher<Obj>();
            var m1 = searcher.CheckMatch(obj, alg, "bc");
            Assert.IsTrue(m1.IsMatched);
            Assert.AreEqual(obj, m1.Object);
            EnumerableAssert.AreEqual(new[] { "abc" }, m1.Matches.Select(m => m.MatchedValue));
            EnumerableAssert.AreEqual(new[] { "1: abc" }, m1.Matches.Select(m => m.FormattedValue));
            var m2 = searcher.CheckMatch(obj, alg, "fgh");
            Assert.IsTrue(m2.IsMatched);
            Assert.AreEqual(obj, m2.Object);
            EnumerableAssert.AreEqual(new[] { "fgh" }, m2.Matches.Select(m => m.MatchedValue));
            EnumerableAssert.AreEqual(new[] { "2: fgh" }, m2.Matches.Select(m => m.FormattedValue));
            var m3 = searcher.CheckMatch(obj, alg, "z");
            Assert.IsTrue(m3.IsMatched);
            Assert.AreEqual(obj, m3.Object);
            EnumerableAssert.AreEqual(new[] { "xyz", "z" }, m3.Matches.Select(m => m.MatchedValue));
            EnumerableAssert.AreEqual(new[] { "1: xyz", "z" }, m3.Matches.Select(m => m.FormattedValue));
            var m4 = searcher.CheckMatch(obj, alg, "c");
            Assert.IsTrue(m4.IsMatched);
            Assert.AreEqual(obj, m4.Object);
            EnumerableAssert.AreEqual(new[] { "abc", "cde" }, m4.Matches.Select(m => m.MatchedValue));
            EnumerableAssert.AreEqual(new[] { "1: abc", "1: cde" }, m4.Matches.Select(m => m.FormattedValue));
            var m5 = searcher.CheckMatch(obj, alg, "a b c d e f g h z");
            Assert.IsTrue(m5.IsMatched);
            Assert.AreEqual(obj, m5.Object);
            EnumerableAssert.AreEqual(new[] { "abc", "cde", "xyz", "fgh", "hija", "z" }.OrderBy(s => s), m5.Matches.Select(m => m.MatchedValue.ToString()).OrderBy(s => s));
            EnumerableAssert.AreEqual(new[] { "1: abc", "1: cde", "1: xyz", "2: fgh", "2: hija", "z" }.OrderBy(s => s), m5.Matches.Select(m => m.FormattedValue).OrderBy(s => s));
            var m6 = searcher.CheckMatch(obj, alg, "q");
            Assert.IsFalse(m6.IsMatched);
            Assert.AreEqual(obj, m6.Object);
            var m7 = searcher.CheckMatch(obj, alg, "a q");
            Assert.IsFalse(m7.IsMatched);
            Assert.AreEqual(obj, m7.Object);
        }

        [TestMethod]
        public void Searcher_CheckMatch_DecimalEquals_Format()
        {
            var obj = new Obj
            {
                PriceList = new List<decimal> { 1.23m, 2.34m, 3.45m, 0.12m },
            };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.PriceList, SearcherPropertyMode.DecimalEquals | SearcherPropertyMode.List, "1: {0:00.000}")
                .Compile();
            var searcher = new Searcher<Obj>();
            var m1 = searcher.CheckMatch(obj, alg, "1.23");
            Assert.IsTrue(m1.IsMatched);
            Assert.AreEqual(obj, m1.Object);
            EnumerableAssert.AreEqual(new[] { 1.23m }, m1.Matches.Select(m => (decimal)m.MatchedValue));
            EnumerableAssert.AreEqual(new[] { FormatDecimal("1: {0:00.000}", 1.23m) }, m1.Matches.Select(m => m.FormattedValue));
        }

        private static string FormatDecimal(string format, decimal val)
        {
            return string.Format(CultureInfo.CurrentUICulture, format, val);
        }

        [TestMethod]
        public void Searcher_CheckMatch_MultipleProperties()
        {
            var obj = new Obj
            {
                Name = "ab0cd",
                Name1 = "cdef",
                Name2 = "a0",
                NameList = new List<string> { "abc", "cde", "xyz" },
                NameList1 = new List<string> { "f000g00h0", "z0" },
                NameList2 = new List<string> { "z0" },
                PriceList = new List<decimal> { 1.23m, 2.34m, 3.45m, 0.12m },
                Amount = 0,
                Price = 0.123m
            };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude, "1: {0}")
                .AddProperty(o => o.Name1, SearcherPropertyMode.StringInclude, "2: {0}")
                .AddProperty(o => o.Name2, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.NameList, SearcherPropertyMode.StringInclude | SearcherPropertyMode.List, "3: {0}")
                .AddProperty(o => o.NameList1, SearcherPropertyMode.StringDigitsInclude | SearcherPropertyMode.List, "4: {0}")
                .AddProperty(o => o.NameList2, SearcherPropertyMode.StringInclude | SearcherPropertyMode.List, "4: {0}")
                .AddProperty(o => o.PriceList, SearcherPropertyMode.DecimalStartsWith | SearcherPropertyMode.List, "5: {0}")
                .AddProperty(o => o.Amount, SearcherPropertyMode.DecimalStartsWith, "6: {0}")
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalStartsWith, "7: {0}")
                .Compile();
            var searcher = new Searcher<Obj>();
            var m1 = searcher.CheckMatch(obj, alg, "0");
            EnumerableAssert.AreEqual(new object[] { "ab0cd", "a0", "f000g00h0", "z0", 0.12m, 0, 0.123m }.OrderBy(s => s.ToString()), m1.Matches.Select(m => m.MatchedValue).OrderBy(s => s.ToString()));
            EnumerableAssert.AreEqual(new[] { "1: ab0cd", "a0", "4: f000g00h0", "4: z0", FormatDecimal("5: {0}", 0.12m), "6: 0", FormatDecimal("7: {0}", 0.123m) }.OrderBy(s => s.ToString()), m1.Matches.Select(m => m.FormattedValue).OrderBy(s => s));
        }

        [TestMethod]
        public void Searcher_Check_StringDigitsInclude()
        {
            var obj = new Obj { Name = "a12b3c456de7", Sub = new Obj { Name = "zxcvb" } };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringDigitsInclude)
                .AddProperty(o => o.Sub.Name, SearcherPropertyMode.StringInclude)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Check(obj, alg, "23456"));
            Assert.IsTrue(searcher.Check(obj, alg, "a12b3c456de7"));
            Assert.IsTrue(searcher.Check(obj, alg, "123cd"));
            Assert.IsFalse(searcher.Check(obj, alg, "abc"));
            Assert.IsFalse(searcher.Check(obj, alg, "134"));
            Assert.IsTrue(searcher.Check(obj, alg, "cv"));
            Assert.IsFalse(searcher.Check(obj, alg, ""));
        }

        [TestMethod]
        public void Searcher_Check_StringDigitsInclude_MultNeedles()
        {
            var obj = new Obj { Name = "a12b3c456de7", Sub = new Obj { Name = "zxcvb" } };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringDigitsInclude)
                .AddProperty(o => o.Sub.Name, SearcherPropertyMode.StringInclude)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Check(obj, alg, "1 2 3"));
            Assert.IsTrue(searcher.Check(obj, alg, "123de zx"));
            Assert.IsFalse(searcher.Check(obj, alg, "134 zxcvb"));
            Assert.IsFalse(searcher.Check(obj, alg, ""));
        }

        [TestMethod]
        public void Searcher_Check_DecimalEquals()
        {
            var obj = new Obj { Name = "abcd", Price = 1234.567m, Amount = 987 };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalEquals)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Check(obj, alg, "1234.567"));
            Assert.IsTrue(searcher.Check(obj, alg, "+1234.567"));
            Assert.IsFalse(searcher.Check(obj, alg, "1234.567+"));
            Assert.IsFalse(searcher.Check(obj, alg, "1234.56"));
            Assert.IsFalse(searcher.Check(obj, alg, "234"));
            Assert.IsFalse(searcher.Check(obj, alg, "567"));
            Assert.IsFalse(searcher.Check(obj, alg, "34.567"));
            Assert.IsFalse(searcher.Check(obj, alg, "0"));
        }

        [TestMethod]
        public void Searcher_Check_DecimalEquals_FailedParse()
        {
            var obj = new Obj { Name = "1", Price = 1m, Amount = 1 };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalEquals)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsFalse(searcher.Check(obj, alg, "01"));
            Assert.IsFalse(searcher.Check(obj, alg, "111111111111111111111111111111111111111111111111111111"));
            Assert.IsFalse(searcher.Check(obj, alg, "1e0"));
        }

        [TestMethod]
        public void Searcher_Check_DecimalEquals_DotOrComma()
        {
            var obj = new Obj { Name = "abcd", Price = 1234.567m, Amount = 987 };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalEquals)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Check(obj, alg, "1234.567"));
            Assert.IsTrue(searcher.Check(obj, alg, "1234,567"));
        }

        [TestMethod]
        public void Searcher_Check_DecimalEquals_Integer()
        {
            var obj = new Obj { Name = "abcd", Amount = 987 };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Amount, SearcherPropertyMode.DecimalEquals)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Check(obj, alg, "987"));
        }

        [TestMethod]
        public void Searcher_Check_DecimalStartsWith_WithFractPart()
        {
            var obj = new Obj { Name = "abcd", Price = 1234.567m };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalStartsWith)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Check(obj, alg, "1234"));
            Assert.IsTrue(searcher.Check(obj, alg, "1234.5"));
            Assert.IsTrue(searcher.Check(obj, alg, "1234.567"));
            Assert.IsFalse(searcher.Check(obj, alg, "1235.5670"));
            Assert.IsFalse(searcher.Check(obj, alg, "1235"));
            Assert.IsFalse(searcher.Check(obj, alg, "1237"));
            Assert.IsFalse(searcher.Check(obj, alg, "1235.4"));
            Assert.IsFalse(searcher.Check(obj, alg, "1235.6"));
            Assert.IsFalse(searcher.Check(obj, alg, "1235.566"));
            Assert.IsFalse(searcher.Check(obj, alg, "1235.568"));
            Assert.IsFalse(searcher.Check(obj, alg, "1235.5671"));
        }

        [TestMethod]
        public void Searcher_Check_DecimalStartsWith_WithoutFractPart()
        {
            var obj = new Obj { Name = "abcd", Price = 1234m };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalStartsWith)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Check(obj, alg, "1234"));
            Assert.IsFalse(searcher.Check(obj, alg, "1234.5"));
            Assert.IsFalse(searcher.Check(obj, alg, "1235"));
            Assert.IsFalse(searcher.Check(obj, alg, "1237"));
        }

        [TestMethod]
        public void Searcher_Check_DecimalStartsWith_NegativeWithFractPart()
        {
            var obj = new Obj { Name = "abcd", Price = -1234.567m };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalStartsWith)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Check(obj, alg, "-1234"));
            Assert.IsTrue(searcher.Check(obj, alg, "-1234.5"));
            Assert.IsTrue(searcher.Check(obj, alg, "-1234.567"));
            Assert.IsFalse(searcher.Check(obj, alg, "1234"));
            Assert.IsFalse(searcher.Check(obj, alg, "1234.5"));
            Assert.IsFalse(searcher.Check(obj, alg, "1234.567"));
            Assert.IsFalse(searcher.Check(obj, alg, "-1235.5670"));
            Assert.IsFalse(searcher.Check(obj, alg, "-1235"));
            Assert.IsFalse(searcher.Check(obj, alg, "-1237"));
            Assert.IsFalse(searcher.Check(obj, alg, "-1235.4"));
            Assert.IsFalse(searcher.Check(obj, alg, "-1235.6"));
            Assert.IsFalse(searcher.Check(obj, alg, "-1235.566"));
            Assert.IsFalse(searcher.Check(obj, alg, "-1235.568"));
            Assert.IsFalse(searcher.Check(obj, alg, "-1235.5671"));
        }

        [TestMethod]
        public void Searcher_Check_DecimalStartsWith_NegativeWithoutFractPart()
        {
            var obj = new Obj { Name = "abcd", Price = -1234m };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalStartsWith)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Check(obj, alg, "-1234"));
            Assert.IsFalse(searcher.Check(obj, alg, "-1234.5"));
            Assert.IsFalse(searcher.Check(obj, alg, "-1235"));
            Assert.IsFalse(searcher.Check(obj, alg, "-1237"));
            Assert.IsFalse(searcher.Check(obj, alg, "1234"));
            Assert.IsFalse(searcher.Check(obj, alg, "1234.5"));
            Assert.IsFalse(searcher.Check(obj, alg, "1235"));
            Assert.IsFalse(searcher.Check(obj, alg, "1237"));
        }

        [TestMethod]
        public void Searcher_Check_StringInclude_EmptySearch()
        {
            var obj = new Obj { Name = "1" };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalStartsWith)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsFalse(searcher.Check(obj, alg, ""));
            Assert.IsFalse(searcher.Check(obj, alg, " "));
            Assert.IsFalse(searcher.Check(obj, alg, "  \n  "));
            Assert.IsFalse(searcher.Check(obj, alg, null));
        }

        [TestMethod]
        public void Searcher_Check_StringInclude_EmptyProperty()
        {
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalStartsWith)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsFalse(searcher.Check(new Obj { Name = null }, alg, "1"));
            Assert.IsFalse(searcher.Check(new Obj { Name = "" }, alg, "2"));
        }

        [TestMethod]
        public void Searcher_Check_StringInclude_EmptySearchAndProperty()
        {
            var obj = new Obj { Name = null };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalStartsWith)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsFalse(searcher.Check(obj, alg, ""));
            Assert.IsFalse(searcher.Check(obj, alg, " "));
            Assert.IsFalse(searcher.Check(obj, alg, "  \n  "));
            Assert.IsFalse(searcher.Check(obj, alg, null));
        }

        [TestMethod]
        public void Searcher_Check_DecimalStartsWith_IgnoreStringPropertiesOnDecimalSearch()
        {
            var obj = new Obj { Name = "abcd 1234.567 xyz", Price = 1234.56m };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalStartsWith)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Check(obj, alg, "1234.5"));
            obj.Price = 78.9m;
            Assert.IsTrue(searcher.Check(obj, alg, "1234.5"));
            alg.Mode = SearcherMode.IgnoreStringPropertiesOnDecimalSearch;
            alg.Compile();
            Assert.IsFalse(searcher.Check(obj, alg, "1234.5"));
        }

        [TestMethod]
        public void Searcher_Check_NoProperties()
        {
            var obj = new Obj { Name = "123", Price = 123m };
            var alg = new SearcherAlgorithm<Obj>().Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsFalse(searcher.Check(obj, alg, "123"));
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Searcher_Check_NotCompiled()
        {
            var obj = new Obj();
            var alg = new SearcherAlgorithm<Obj>();
            var searcher = new Searcher<Obj>();
            searcher.Check(obj, alg, "s");
        }

        [TestMethod]
        [Ignore]
        public void Searcher_Benchmark()
        {
            var w = new Stopwatch();
            var objs = Enumerable.Repeat(0, 100000).Select(i => new Obj
            {
                Name = Randomizer.GetRandomStringLatin1AlphaNum(40),
                Name1 = Randomizer.GetRandomStringLatin1AlphaNum(10),
                Name2 = Randomizer.GetRandomStringLatin1AlphaNum(15),
                Name3 = Randomizer.GetRandomStringLatin1AlphaNum(20),
                Name4 = Randomizer.GetRandomStringLatin1AlphaNum(25),
                Name5 = Randomizer.GetRandomStringLatin1AlphaNum(30),
            }).ToList();
            const SearcherPropertyMode mode = SearcherPropertyMode.StringDigitsInclude;
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, mode)
                .AddProperty(o => o.Name1, mode)
                .AddProperty(o => o.Name2, mode)
                .AddProperty(o => o.Name3, mode)
                .AddProperty(o => o.Name4, mode)
                .AddProperty(o => o.Name5, mode)
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalStartsWith)
                .Compile();
            var searcher = new Searcher<Obj>();
            string str = string.Format("{0} {1} {2} {3} {4}",
                Randomizer.GetRandomStringLatin1AlphaNum(10), Randomizer.GetRandomStringLatin1AlphaNum(12),
                Randomizer.GetRandomStringLatin1AlphaNum(6), "1",
                Randomizer.GetRandomStringLatin1AlphaNum(18)
                );
            searcher.Filter(objs, alg, str).Take(1000).ToList(); // warm up
            w.Start();
            int num = searcher.Filter(objs, alg, str).ToList().Count;
            w.Stop();
            throw new Exception(string.Format("Benchmark test: found {0} objects from {1} in {2} ms", num, objs.Count, w.ElapsedMilliseconds));
        }

        private class Obj
        {
            public string Name { get; set; }
            public string Name1 { get; set; }
            public string Name2 { get; set; }
            public string Name3 { get; set; }
            public string Name4 { get; set; }
            public string Name5 { get; set; }
            public decimal Price { get; set; }
            public int Amount { get; set; }
            public Obj Sub { get; set; }
            public List<string> NameList { get; set; }
            public List<string> NameList1 { get; set; }
            public List<string> NameList2 { get; set; }
            public List<decimal> PriceList { get; set; }
        }
    }
}
