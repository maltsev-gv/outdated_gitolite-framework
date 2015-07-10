using System;
using NUnit.Framework;
using Resto.Framework.Common.Search;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Search
{
    [TestFixture]
    public class SearchAlgorithmTest : TestFixtureBase
    {
        [Test]
        [ExpectedException(typeof(InvalidOperationException))]
        public void SearchAlgorithm_Match_NotCompiled()
        {
            var obj = new Obj();
            var alg = new SearchAlgorithm<Obj>();
            alg.Check(obj, new SearchToken("s", alg.NeedParseDecimal, alg.NeedParseDigits, alg.NeedParsePhones));
        }

        private class Obj { }
    }
}
