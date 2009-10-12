using System;
using System.Linq.Expressions;

namespace Resto.Framework.Common.Search
{
    public partial class SearcherAlgorithm<TObj>
    {
        private interface IAlgorithmCompiler
        {
            Expression<Func<SearcherNeedle<TObj>, bool>> IsActive { get; set; }
            Expression ConstructCheck(SearcherAlgorithm<TObj> alg);
            Expression ConstructMatch(SearcherAlgorithm<TObj> alg);
        }
    }
}
