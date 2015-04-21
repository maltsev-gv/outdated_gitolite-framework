using JetBrains.Annotations;
using NUnit.Framework;
using Resto.Framework.Common;
using Resto.Framework.Common.Search;
using Resto.Framework.Testing;
using Resto.Framework.Testing.Aspects;
using Resto.Framework.Testing.MoqExtensions;

namespace Resto.UnitTests.Framework.Common.Search
{
    [TestFixture]
    [UnityFactoryContainerMock(typeof(ILogFactory))]
    public sealed class SearcherNeedleTest : TestFixtureBase
    {
        protected override void SetUp()
        {
            LogFactory.Instance.MoqExpectGetLogger(typeof(SearcherAlgorithm<Obj>));
        }

        [Test]
        public void SearcherNeedle_IsDecimal()
        {
            var alg = MockSearcherAlgorithm();
            Assert.IsTrue(
                new SearcherToken("123", alg.NeedParseDecimal, alg.NeedParseDigits, alg.NeedParsePhones).IsDecimal);
            Assert.IsTrue(
                new SearcherToken("123.45", alg.NeedParseDecimal, alg.NeedParseDigits, alg.NeedParsePhones).IsDecimal);
            Assert.IsFalse(
                new SearcherToken("111111111111111111111111111111111111111111111111111111111111111111",
                                  alg.NeedParseDecimal, alg.NeedParseDigits, alg.NeedParsePhones).IsDecimal);
            Assert.IsFalse(
                new SearcherToken("1e10", alg.NeedParseDecimal, alg.NeedParseDigits, alg.NeedParsePhones).IsDecimal);
                // exponenta disabled 
            Assert.IsFalse(
                new SearcherToken("1e1000", alg.NeedParseDecimal, alg.NeedParseDigits, alg.NeedParsePhones).IsDecimal);
            Assert.IsTrue(
                new SearcherToken("0", alg.NeedParseDecimal, alg.NeedParseDigits, alg.NeedParsePhones).IsDecimal);
            Assert.IsFalse(
                new SearcherToken("0123", alg.NeedParseDecimal, alg.NeedParseDigits, alg.NeedParsePhones).IsDecimal);
            Assert.IsFalse(
                new SearcherToken("0.123", alg.NeedParseDecimal, alg.NeedParseDigits, alg.NeedParsePhones).IsDecimal);
            Assert.IsFalse(
                new SearcherToken("0.", alg.NeedParseDecimal, alg.NeedParseDigits, alg.NeedParsePhones).IsDecimal);
        }

        private static SearcherAlgorithm<Obj> MockSearcherAlgorithm()
        {
            return new SearcherAlgorithm<Obj>().AddProperty(o => 0m, SearcherPropertyMode.DecimalEquals).Freeze();
        }

        [UsedImplicitly]
        private class Obj { }
    }
}
