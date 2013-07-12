using System;

namespace Resto.Framework.Common.Search
{
    public partial class SearcherAlgorithm<TObj>
    {
        private interface ISearchTokenProcessor
        {
            Func<SearcherToken, bool> IsActiveOnToken { get; set; }
            Func<SearcherMode, Type, SearcherPropertyMode, bool> PropFilter { get; set; }
            bool Check(TObj objToCheck, SearcherToken searchToken);
            int Match(TObj objectToMatch, SearcherMatchesContainer<TObj> matchesContainer, SearcherToken searchToken);
            void Freeze(SearcherAlgorithm<TObj> algorithm);
        }
    }
}
