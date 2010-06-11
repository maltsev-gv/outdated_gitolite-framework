using System.Collections.Generic;
using System.Linq;

namespace Resto.Framework.Common.Search
{
    public abstract class SearcherMatch
    {
        public abstract object ObjectUntyped { get; }
    }

    public class SearcherMatch<TObj> : SearcherMatch
    {
        public TObj Object { get; private set; }
        public override object ObjectUntyped { get { return Object; } }
        public List<SearcherMatchItem> Matches { get; private set; }

        public SearcherMatch(TObj obj)
        {
            Object = obj;
        }

        public SearcherMatch(TObj obj, bool emptyMatch)
        {
            Object = obj;
            if (emptyMatch)
                Matches = emptyMatches;
        }

        public void AddMatch(SearcherMatchItem match)
        {
            if (Matches == null)
                Matches = new List<SearcherMatchItem>();
            Matches.Add(match);
        }

        public void Clear()
        {
            Matches = null;
        }

        internal void Unique()
        {
            if (Matches == null)
                return;
            Matches.Set(Matches.Distinct().ToList());
        }

        public bool IsMatched
        {
            get { return Matches != null && Matches.Count > 0; }
        }

        public override bool Equals(object obj)
        {
            return obj is SearcherMatch<TObj> && ReferenceEquals(((SearcherMatch<TObj>)obj).Object, Object);
        }

        public override int GetHashCode()
        {
            return ReferenceEquals(Object, null) ? 0 : Object.GetHashCode();
        }

        public static readonly List<SearcherMatchItem> emptyMatches =
            new List<SearcherMatchItem> { new SearcherMatchItem(null, null) };
    }
}
