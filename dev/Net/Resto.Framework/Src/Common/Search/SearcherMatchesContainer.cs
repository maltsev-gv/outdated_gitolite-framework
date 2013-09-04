using System.Collections.Generic;
using System.Linq;

namespace Resto.Framework.Common.Search
{
    public interface ISearcherMatchesContainer
    {
        object ObjectUntyped { get; }
    }

    public sealed class SearcherMatchesContainer<TObj> : ISearcherMatchesContainer
    {
        private static readonly List<SearcherMatchItem<TObj>> EmptyMatches =
            new List<SearcherMatchItem<TObj>> { new SearcherMatchItem<TObj>(null, null) };

        public TObj Object { get; private set; }
        public object ObjectUntyped { get { return Object; } }
        public List<SearcherMatchItem<TObj>> Matches { get; private set; }

        private string formattedMatchesStringView;
        public string FormattedMatchesStringView
        {
            get
            {
                return formattedMatchesStringView
                    ?? (formattedMatchesStringView = Matches == null
                            ? string.Empty
                            : Matches.Select(m => m.FormattedValue).Join(", "));
            }
        }

        private void InvalidateFormattedMatchesStringView()
        {
            formattedMatchesStringView = null;
        }

        public SearcherMatchesContainer(TObj obj)
        {
            Object = obj;
        }

        public SearcherMatchesContainer(TObj obj, bool emptyMatch)
        {
            Object = obj;
            if (emptyMatch)
                Matches = EmptyMatches;
        }

        public void AddMatch(SearcherMatchItem<TObj> match)
        {
            if (Matches == null)
                Matches = new List<SearcherMatchItem<TObj>>();
            Matches.Add(match);

            InvalidateFormattedMatchesStringView();
        }

        internal void Unique()
        {
            if (Matches == null)
                return;

            if (Matches.Count > 1)
                Matches = Matches.Distinct().ToList();

            InvalidateFormattedMatchesStringView();
        }

        public bool IsMatched
        {
            get { return Matches != null && Matches.Count > 0; }
        }

        public override bool Equals(object obj)
        {
            return obj is SearcherMatchesContainer<TObj> && ReferenceEquals(((SearcherMatchesContainer<TObj>)obj).Object, Object);
        }

        public override int GetHashCode()
        {
            return ReferenceEquals(Object, null) ? 0 : Object.GetHashCode();
        }
    }
}
