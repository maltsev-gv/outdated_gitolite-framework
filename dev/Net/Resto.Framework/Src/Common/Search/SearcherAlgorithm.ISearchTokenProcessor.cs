using System;

namespace Resto.Framework.Common.Search
{
    public partial class SearcherAlgorithm<TObj>
    {
        private interface ISearchTokenProcessor
        {
            Func<SearcherToken, bool> IsActiveOnToken { get; }
            bool Check(TObj objToCheck, SearcherToken searchToken);
            bool Match(TObj objectToMatch, SearcherMatchesContainer<TObj> matchesContainer, SearcherToken searchToken);
            void Freeze(SearcherAlgorithm<TObj> algorithm);
        }
    }
}
