using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.Framework.Common.Search;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.Search
{
    [TestClass]
    public class SearcherAlgorithmTest : TestBase
    {
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void SearcherAlgorithm_Match_NotCompiled()
        {
            var obj = new Obj();
            var alg = new SearcherAlgorithm<Obj>();
            alg.Match(obj, new SearcherNeedle<Obj>(alg, "s"));
        }

        private class Obj { }
    }
}
