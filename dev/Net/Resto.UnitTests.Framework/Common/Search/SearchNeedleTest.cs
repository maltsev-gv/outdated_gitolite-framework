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
    public sealed class SearchNeedleTest : TestFixtureBase
    {
        protected override void SetUp()
        {
            LogFactory.Instance.MoqExpectGetLogger(typeof(SearchAlgorithm<Obj>));
        }

        [Test]
        public void SearcherNeedle_IsDecimal()
        {
            var alg = MockSearcherAlgorithm();
            Assert.IsTrue(
                new SearchToken("123", alg.NeedParseDecimal, alg.NeedParseDigits, alg.NeedParsePhones).IsDecimal);
            Assert.IsTrue(
                new SearchToken("123.45", alg.NeedParseDecimal, alg.NeedParseDigits, alg.NeedParsePhones).IsDecimal);
            Assert.IsFalse(
                new SearchToken("111111111111111111111111111111111111111111111111111111111111111111",
                                  alg.NeedParseDecimal, alg.NeedParseDigits, alg.NeedParsePhones).IsDecimal);
            Assert.IsFalse(
                new SearchToken("1e10", alg.NeedParseDecimal, alg.NeedParseDigits, alg.NeedParsePhones).IsDecimal);
                // exponenta disabled 
            Assert.IsFalse(
                new SearchToken("1e1000", alg.NeedParseDecimal, alg.NeedParseDigits, alg.NeedParsePhones).IsDecimal);
            Assert.IsTrue(
                new SearchToken("0", alg.NeedParseDecimal, alg.NeedParseDigits, alg.NeedParsePhones).IsDecimal);
            Assert.IsFalse(
                new SearchToken("0123", alg.NeedParseDecimal, alg.NeedParseDigits, alg.NeedParsePhones).IsDecimal);
            Assert.IsFalse(
                new SearchToken("0.123", alg.NeedParseDecimal, alg.NeedParseDigits, alg.NeedParsePhones).IsDecimal);
            Assert.IsFalse(
                new SearchToken("0.", alg.NeedParseDecimal, alg.NeedParseDigits, alg.NeedParsePhones).IsDecimal);
        }

        private static SearchAlgorithm<Obj> MockSearcherAlgorithm()
        {
            return new SearchAlgorithm<Obj>().AddProperty(o => 0m, PropertySearchMode.DecimalEquals).Freeze();
        }

        [UsedImplicitly]
        private class Obj { }
    }
}
