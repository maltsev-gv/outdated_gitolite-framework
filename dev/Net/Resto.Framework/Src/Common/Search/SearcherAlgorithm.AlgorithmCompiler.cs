using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

// ReSharper disable AssignNullToNotNullAttribute
// ReSharper disable InvokeAsExtensionMethod
namespace Resto.Framework.Common.Search
{
    public partial class SearcherAlgorithm<TObj>
    {
        /// <summary>
        /// Компилятор части алгоритма, соответствующей обработке частей запросов <see cref="SearcherToken"/>.
        /// В текущей реализации в зависимости от значения <see cref="SearcherToken.IsDecimal"/> используются строковая или
        /// цифровая реализация.
        /// </summary>
        private class SearchTokenProcessor : ISearchTokenProcessor
        {
            // ReSharper disable MemberCanBePrivate.Local
            public Func<SearcherMode, Type, bool> PropFilter { get; set; }
            public List<Type> ConvertedTypes { get; set; }
            // ReSharper restore MemberCanBePrivate.Local

            public Dictionary<SearcherPropertyMode, Func<object, SearcherToken, bool>> SearchMethods { get; set; }
            public Func<SearcherToken, bool> IsActiveOnToken { get; set; }

            private bool CheckSingleProperty(TObj objToCheck, SearcherPropertyInfo<TObj> propertyToCheck, SearcherToken searchToken)
            {
                var searchMethod = SearchMethods[propertyToCheck.Mode & SearcherPropertyMode.AllModes];
                var propertyValue = propertyToCheck.PropertyGetter(objToCheck);
                return searchMethod(propertyValue, searchToken);
            }

            private bool CheckListProperty(TObj objectToCheck, SearcherPropertyInfo<TObj> propertyToCheck, SearcherToken searchToken)
            {
                var searchMethod = SearchMethods[propertyToCheck.Mode & SearcherPropertyMode.AllModes];
                var collection = ((IEnumerable)propertyToCheck.PropertyGetter(objectToCheck)).Cast<object>();
                return collection.Any(n => searchMethod(n, searchToken));
            }

            public bool Check(TObj objToCheck, SearcherToken searchToken)
            {
                CheckFreezed();

                return activeProperties.Any(p => p.Mode.Contains(SearcherPropertyMode.List) ? CheckListProperty(objToCheck, p, searchToken)
                                                                                          : CheckSingleProperty(objToCheck, p, searchToken));
            }

            public int Match(TObj objectToMatch, SearcherMatchesContainer<TObj> matchesContainer, SearcherToken searchToken)
            {
                CheckFreezed();

                return activeProperties.Sum(ap => ap.Mode.Contains(SearcherPropertyMode.List)
                                                        ? MatchListProperty(objectToMatch, ap, matchesContainer, searchToken)
                                                        : MatchSingleProperty(objectToMatch, ap, matchesContainer, searchToken));
            }

            private SearcherPropertyInfo<TObj>[] activeProperties;

            public void Freeze(SearcherAlgorithm<TObj> algorithm)
            {
                activeProperties = algorithm.properties
                    .Where(prop => PropFilter(algorithm.Mode, prop.Type))
                    .ToArray();

            }

            private int MatchSingleProperty(TObj objToCheck, SearcherPropertyInfo<TObj> propertyToCheck,
                                            SearcherMatchesContainer<TObj> matchesContainer, SearcherToken searchToken)
            {
                var searchMethod = SearchMethods[propertyToCheck.Mode & SearcherPropertyMode.AllModes];
                var property = propertyToCheck.PropertyGetter(objToCheck);
                return searchMethod(property, searchToken) ? AddMatch(matchesContainer, propertyToCheck, property) : 0;
            }

            private int MatchListProperty(TObj objToCheck, SearcherPropertyInfo<TObj> propertyToCheck,
                                            SearcherMatchesContainer<TObj> matchesContainer, SearcherToken searchToken)
            {
                var searchMethod = SearchMethods[propertyToCheck.Mode & SearcherPropertyMode.AllModes];
                var collection = ((IEnumerable)propertyToCheck.PropertyGetter(objToCheck)).Cast<object>();
                return collection.Sum(c => searchMethod(c, searchToken) ? AddMatch(matchesContainer, propertyToCheck, c) : 0);
            }

            private static int AddMatch(SearcherMatchesContainer<TObj> matchesContainer, SearcherPropertyInfo<TObj> prop, object propValue)
            {
                matchesContainer.AddMatch(new SearcherMatchItem<TObj>(prop, propValue));
                return 1;
            }

            private void CheckFreezed()
            {
                if (activeProperties == null)
                    throw new InvalidOperationException("Algorithm compiled should be freezed in search process.");
            }
        }
    }
}
