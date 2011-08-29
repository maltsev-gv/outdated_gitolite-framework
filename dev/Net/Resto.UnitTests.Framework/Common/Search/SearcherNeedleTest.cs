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
    [UnityFactoryMock(typeof(ILogFactory))]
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
            Assert.IsTrue(new SearcherNeedle<Obj>(alg, "123").IsDecimal);
            Assert.IsTrue(new SearcherNeedle<Obj>(alg, "123.45").IsDecimal);
            Assert.IsFalse(new SearcherNeedle<Obj>(alg, "111111111111111111111111111111111111111111111111111111111111111111").IsDecimal);
            Assert.IsFalse(new SearcherNeedle<Obj>(alg, "1e10").IsDecimal); // exponenta disabled
            Assert.IsFalse(new SearcherNeedle<Obj>(alg, "1e1000").IsDecimal);
            Assert.IsTrue(new SearcherNeedle<Obj>(alg, "0").IsDecimal);
            Assert.IsFalse(new SearcherNeedle<Obj>(alg, "0123").IsDecimal);
            Assert.IsFalse(new SearcherNeedle<Obj>(alg, "0.123").IsDecimal);
            Assert.IsFalse(new SearcherNeedle<Obj>(alg, "0.").IsDecimal);
        }

        private static SearcherAlgorithm<Obj> MockSearcherAlgorithm()
        {
            return new SearcherAlgorithm<Obj>().AddProperty(o => 0m, SearcherPropertyMode.DecimalEquals).Compile();
        }

        [UsedImplicitly]
        private class Obj { }
    }
}
