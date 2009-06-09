using System;
using System.Collections.Generic;
using System.Linq;

namespace Resto.Framework.Common.Search
{
    public class Searcher<TObj>
    {
        public bool Match(TObj obj, SearcherAlgorithm<TObj> alg, string searchString)
        {
            var needles = SplitSearchString(searchString).Select(search => new SearcherNeedle<TObj>(alg, search)).ToList();
            return needles.Any() ? needles.All(needle => alg.Match(obj, needle)) : false;
        }

        public IEnumerable<TObj> Filter(IEnumerable<TObj> source, SearcherAlgorithm<TObj> alg, string searchString)
        {
            var needles = SplitSearchString(searchString).Select(search => new SearcherNeedle<TObj>(alg, search)).ToList();
            return needles.Any() ? source.Where(obj => needles.All(needle => alg.Match(obj, needle))) : Enumerable.Empty<TObj>();
        }

        private static string[] SplitSearchString(string searchString)
        {
            return !string.IsNullOrEmpty(searchString)
                ? searchString.Split(new[] { ' ', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                : new string[0];
        }
    }
}
