using System;
using System.Diagnostics;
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
        public void Searcher_Match_StringInclude()
        {
            var obj = new Obj { Name = "abcde", Sub = new Obj { Name = "zxcvb" } };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Sub.Name, SearcherPropertyMode.StringInclude)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Match(obj, alg, "abc"));
            Assert.IsTrue(searcher.Match(obj, alg, "abcde"));
            Assert.IsFalse(searcher.Match(obj, alg, "dfe"));
            Assert.IsTrue(searcher.Match(obj, alg, "cv"));
            Assert.IsFalse(searcher.Match(obj, alg, "xz"));
            Assert.IsFalse(searcher.Match(obj, alg, ""));
        }

        [TestMethod]
        public void Searcher_Match_StringInclude_MultNeedles()
        {
            var obj = new Obj { Name = "abcde", Sub = new Obj { Name = "zxcvb" } };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Sub.Name, SearcherPropertyMode.StringInclude)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Match(obj, alg, "abc cd"));
            Assert.IsTrue(searcher.Match(obj, alg, "de zx a"));
            Assert.IsFalse(searcher.Match(obj, alg, "a ez"));
            Assert.IsFalse(searcher.Match(obj, alg, ""));
        }

        [TestMethod]
        public void Searcher_Match_StringDigitsInclude()
        {
            var obj = new Obj { Name = "a12b3c456de7", Sub = new Obj { Name = "zxcvb" } };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringDigitsInclude)
                .AddProperty(o => o.Sub.Name, SearcherPropertyMode.StringInclude)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Match(obj, alg, "23456"));
            Assert.IsTrue(searcher.Match(obj, alg, "a12b3c456de7"));
            Assert.IsTrue(searcher.Match(obj, alg, "123cd"));
            Assert.IsFalse(searcher.Match(obj, alg, "abc"));
            Assert.IsFalse(searcher.Match(obj, alg, "134"));
            Assert.IsTrue(searcher.Match(obj, alg, "cv"));
            Assert.IsFalse(searcher.Match(obj, alg, ""));
        }

        [TestMethod]
        public void Searcher_Match_StringDigitsInclude_MultNeedles()
        {
            var obj = new Obj { Name = "a12b3c456de7", Sub = new Obj { Name = "zxcvb" } };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringDigitsInclude)
                .AddProperty(o => o.Sub.Name, SearcherPropertyMode.StringInclude)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Match(obj, alg, "1 2 3"));
            Assert.IsTrue(searcher.Match(obj, alg, "123de zx"));
            Assert.IsFalse(searcher.Match(obj, alg, "134 zxcvb"));
            Assert.IsFalse(searcher.Match(obj, alg, ""));
        }

        [TestMethod]
        public void Searcher_Match_DecimalEquals()
        {
            var obj = new Obj { Name = "abcd", Price = 1234.567m, Amount = 987 };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalEquals)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Match(obj, alg, "1234.567"));
            Assert.IsTrue(searcher.Match(obj, alg, "+1234.567"));
            Assert.IsFalse(searcher.Match(obj, alg, "1234.567+"));
            Assert.IsFalse(searcher.Match(obj, alg, "1234.56"));
            Assert.IsFalse(searcher.Match(obj, alg, "234"));
            Assert.IsFalse(searcher.Match(obj, alg, "567"));
            Assert.IsFalse(searcher.Match(obj, alg, "34.567"));
            Assert.IsFalse(searcher.Match(obj, alg, "0"));
        }

        [TestMethod]
        public void Searcher_Match_DecimalEquals_FailedParse()
        {
            var obj = new Obj { Name = "1", Price = 1m, Amount = 1 };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalEquals)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsFalse(searcher.Match(obj, alg, "01"));
            Assert.IsFalse(searcher.Match(obj, alg, "111111111111111111111111111111111111111111111111111111"));
            Assert.IsFalse(searcher.Match(obj, alg, "1e0"));
        }

        [TestMethod]
        public void Searcher_Match_DecimalEquals_DotOrComma()
        {
            var obj = new Obj { Name = "abcd", Price = 1234.567m, Amount = 987 };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalEquals)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Match(obj, alg, "1234.567"));
            Assert.IsTrue(searcher.Match(obj, alg, "1234,567"));
        }

        [TestMethod]
        public void Searcher_Match_DecimalEquals_Integer()
        {
            var obj = new Obj { Name = "abcd", Amount = 987 };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Amount, SearcherPropertyMode.DecimalEquals)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Match(obj, alg, "987"));
        }

        [TestMethod]
        public void Searcher_Match_DecimalStartsWith_WithFractPart()
        {
            var obj = new Obj { Name = "abcd", Price = 1234.567m };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalStartsWith)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Match(obj, alg, "1234"));
            Assert.IsTrue(searcher.Match(obj, alg, "1234.5"));
            Assert.IsTrue(searcher.Match(obj, alg, "1234.567"));
            Assert.IsFalse(searcher.Match(obj, alg, "1235.5670"));
            Assert.IsFalse(searcher.Match(obj, alg, "1235"));
            Assert.IsFalse(searcher.Match(obj, alg, "1237"));
            Assert.IsFalse(searcher.Match(obj, alg, "1235.4"));
            Assert.IsFalse(searcher.Match(obj, alg, "1235.6"));
            Assert.IsFalse(searcher.Match(obj, alg, "1235.566"));
            Assert.IsFalse(searcher.Match(obj, alg, "1235.568"));
            Assert.IsFalse(searcher.Match(obj, alg, "1235.5671"));
        }

        [TestMethod]
        public void Searcher_Match_DecimalStartsWith_WithoutFractPart()
        {
            var obj = new Obj { Name = "abcd", Price = 1234m };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalStartsWith)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Match(obj, alg, "1234"));
            Assert.IsFalse(searcher.Match(obj, alg, "1234.5"));
            Assert.IsFalse(searcher.Match(obj, alg, "1235"));
            Assert.IsFalse(searcher.Match(obj, alg, "1237"));
        }

        [TestMethod]
        public void Searcher_Match_DecimalStartsWith_NegativeWithFractPart()
        {
            var obj = new Obj { Name = "abcd", Price = -1234.567m };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalStartsWith)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Match(obj, alg, "-1234"));
            Assert.IsTrue(searcher.Match(obj, alg, "-1234.5"));
            Assert.IsTrue(searcher.Match(obj, alg, "-1234.567"));
            Assert.IsFalse(searcher.Match(obj, alg, "1234"));
            Assert.IsFalse(searcher.Match(obj, alg, "1234.5"));
            Assert.IsFalse(searcher.Match(obj, alg, "1234.567"));
            Assert.IsFalse(searcher.Match(obj, alg, "-1235.5670"));
            Assert.IsFalse(searcher.Match(obj, alg, "-1235"));
            Assert.IsFalse(searcher.Match(obj, alg, "-1237"));
            Assert.IsFalse(searcher.Match(obj, alg, "-1235.4"));
            Assert.IsFalse(searcher.Match(obj, alg, "-1235.6"));
            Assert.IsFalse(searcher.Match(obj, alg, "-1235.566"));
            Assert.IsFalse(searcher.Match(obj, alg, "-1235.568"));
            Assert.IsFalse(searcher.Match(obj, alg, "-1235.5671"));
        }

        [TestMethod]
        public void Searcher_Match_DecimalStartsWith_NegativeWithoutFractPart()
        {
            var obj = new Obj { Name = "abcd", Price = -1234m };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalStartsWith)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Match(obj, alg, "-1234"));
            Assert.IsFalse(searcher.Match(obj, alg, "-1234.5"));
            Assert.IsFalse(searcher.Match(obj, alg, "-1235"));
            Assert.IsFalse(searcher.Match(obj, alg, "-1237"));
            Assert.IsFalse(searcher.Match(obj, alg, "1234"));
            Assert.IsFalse(searcher.Match(obj, alg, "1234.5"));
            Assert.IsFalse(searcher.Match(obj, alg, "1235"));
            Assert.IsFalse(searcher.Match(obj, alg, "1237"));
        }

        [TestMethod]
        public void Searcher_Match_StringInclude_EmptySearch()
        {
            var obj = new Obj { Name = "1" };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalStartsWith)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsFalse(searcher.Match(obj, alg, ""));
            Assert.IsFalse(searcher.Match(obj, alg, " "));
            Assert.IsFalse(searcher.Match(obj, alg, "  \n  "));
            Assert.IsFalse(searcher.Match(obj, alg, null));
        }

        [TestMethod]
        public void Searcher_Match_StringInclude_EmptyProperty()
        {
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalStartsWith)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsFalse(searcher.Match(new Obj { Name = null }, alg, "1"));
            Assert.IsFalse(searcher.Match(new Obj { Name = "" }, alg, "2"));
        }

        [TestMethod]
        public void Searcher_Match_StringInclude_EmptySearchAndProperty()
        {
            var obj = new Obj { Name = null };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalStartsWith)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsFalse(searcher.Match(obj, alg, ""));
            Assert.IsFalse(searcher.Match(obj, alg, " "));
            Assert.IsFalse(searcher.Match(obj, alg, "  \n  "));
            Assert.IsFalse(searcher.Match(obj, alg, null));
        }

        [TestMethod]
        public void Searcher_Match_DecimalStartsWith_IgnoreStringPropertiesOnDecimalSearch()
        {
            var obj = new Obj { Name = "abcd 1234.567 xyz", Price = 1234.56m };
            var alg = new SearcherAlgorithm<Obj>()
                .AddProperty(o => o.Name, SearcherPropertyMode.StringInclude)
                .AddProperty(o => o.Price, SearcherPropertyMode.DecimalStartsWith)
                .Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsTrue(searcher.Match(obj, alg, "1234.5"));
            obj.Price = 78.9m;
            Assert.IsTrue(searcher.Match(obj, alg, "1234.5"));
            alg.Mode = SearcherMode.IgnoreStringPropertiesOnDecimalSearch;
            alg.Compile();
            Assert.IsFalse(searcher.Match(obj, alg, "1234.5"));
        }

        [TestMethod]
        public void Searcher_Match_NoProperties()
        {
            var obj = new Obj { Name = "123", Price = 123m };
            var alg = new SearcherAlgorithm<Obj>().Compile();
            var searcher = new Searcher<Obj>();
            Assert.IsFalse(searcher.Match(obj, alg, "123"));
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Searcher_Match_NotCompiled()
        {
            var obj = new Obj();
            var alg = new SearcherAlgorithm<Obj>();
            var searcher = new Searcher<Obj>();
            searcher.Match(obj, alg, "s");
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
        }
    }
}
