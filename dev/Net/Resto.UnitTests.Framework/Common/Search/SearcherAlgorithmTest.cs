using System;
using NUnit.Framework;
using Resto.Framework.Common.Search;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Search
{
    [TestFixture]
    public class SearcherAlgorithmTest : TestFixtureBase
    {
        [Test]
        [ExpectedException(typeof(InvalidOperationException))]
        public void SearcherAlgorithm_Match_NotCompiled()
        {
            var obj = new Obj();
            var alg = new SearcherAlgorithm<Obj>();
            alg.Check(obj, new SearcherToken("s", alg.NeedParseDecimal, alg.NeedParseDigits, alg.NeedParsePhones));
        }

        private class Obj { }
    }
}
