using System;
using System.Globalization;

namespace Resto.Framework.Common.Search
{
    public class SearcherMatchItem : IEquatable<SearcherMatchItem>
    {
        private SearcherPropertyInfo Property { get; set; }
        public object MatchedValue { get; set; }
        public string SearchPropertyKey { get { return Property != null ? Property.SearchPropertyKey : null; } }

        internal SearcherMatchItem(SearcherPropertyInfo property, object matchedValue)
        {
            Property = property;
            MatchedValue = matchedValue;
        }

        public string FormattedValue
        {
            get
            {
                return Property == null
                    ? string.Empty
                    : Property.Format == null
                        ? string.Format(CultureInfo.CurrentUICulture, "{0}", MatchedValue)
                        : string.Format(CultureInfo.CurrentUICulture, Property.Format, MatchedValue);
            }
        }

        bool IEquatable<SearcherMatchItem>.Equals(SearcherMatchItem other)
        {
            return MatchedValue == other.MatchedValue;
        }

        public override int GetHashCode()
        {
            return MatchedValue != null ? MatchedValue.GetHashCode() : 0;
        }
    }
}
