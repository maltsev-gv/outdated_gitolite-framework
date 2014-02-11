using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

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
        private sealed class SearchTokenProcessor : ISearchTokenProcessor
        {
            // ReSharper disable MemberCanBePrivate.Local
            public Func<SearcherMode, Type, SearcherPropertyMode, bool> PropFilter { get; set; }
            public List<Type> ConvertedTypes { get; set; }
            // ReSharper restore MemberCanBePrivate.Local

            public Dictionary<SearcherPropertyMode, Func<object, SearcherToken, bool>> SearchMethods { get; set; }
            public Func<SearcherToken, bool> IsActiveOnToken { get; set; }

            private bool CheckSingleProperty(TObj objToCheck, SearcherPropertyInfo<TObj> propertyToCheck, SearcherToken searchToken)
            {
                var propertyValue = propertyToCheck.PropertyGetter(objToCheck);
                return propertyToCheck.SearchMethod(propertyValue, searchToken);
            }

            private bool CheckListProperty(TObj objectToCheck, SearcherPropertyInfo<TObj> propertyToCheck, SearcherToken searchToken)
            {
                var collection = ((IEnumerable)propertyToCheck.PropertyGetter(objectToCheck)).Cast<object>();
                return collection.Any(n => propertyToCheck.SearchMethod(n, searchToken));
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

                var sum = 0;
                for (var i = 0; i < activeProperties.Length; i++)
                {
                    var activeProperty = activeProperties[i];
                    sum += activeProperty.MatchMethod(objectToMatch, activeProperty, matchesContainer, searchToken);
                }
                return sum;
            }

            private SearcherPropertyInfo<TObj>[] activeProperties;

            public void Freeze(SearcherAlgorithm<TObj> algorithm)
            {
                activeProperties = algorithm.properties
                    .Where(prop => PropFilter(algorithm.Mode, prop.Type, prop.Mode))
                    .Do(prop =>
                        {
                            prop.SearchMethod = SearchMethods[prop.Mode & SearcherPropertyMode.AllModes];
                            prop.MatchMethod = prop.Mode.Contains(SearcherPropertyMode.List)
                                                   ? MatchListProperty
                                                   : (Func<TObj, SearcherPropertyInfo<TObj>, SearcherMatchesContainer<TObj>, SearcherToken, int>)MatchSingleProperty;
                            prop.MatchListPropertyGenericMethod = prop.ListItemPropertyGetter == null ? null : (Func<SearcherPropertyInfo<TObj>, SearcherMatchesContainer<TObj>, SearcherToken, object, int>)
                                Delegate.CreateDelegate(typeof(Func<SearcherPropertyInfo<TObj>, SearcherMatchesContainer<TObj>, SearcherToken, object, int>),
                                GetType().GetMethod("MatchListPropertyGeneric", BindingFlags.Static | BindingFlags.NonPublic).MakeGenericMethod(prop.ListItemType));
                        })
                    .ToArray();
            }

            private int MatchSingleProperty(TObj objToCheck, SearcherPropertyInfo<TObj> propertyToCheck,
                                            SearcherMatchesContainer<TObj> matchesContainer, SearcherToken searchToken)
            {
                var property = propertyToCheck.PropertyGetter(objToCheck);
                return propertyToCheck.SearchMethod(property, searchToken) ? AddMatch(matchesContainer, propertyToCheck, property) : 0;
            }

            private int MatchListProperty(TObj objToCheck, SearcherPropertyInfo<TObj> propertyToCheck,
                                            SearcherMatchesContainer<TObj> matchesContainer, SearcherToken searchToken)
            {
                // TODO: Выполнить рефакторинг, заменив все возможные виды доступа к данным для поиска 
                //       из методов MatchListProperty и MatchSingleProperty на набор обобщённых классов с общим интерфейсом.
                //       Это позволит избавиться от лишних приведений типов, от требования реализовывать IList и от условной логики

                // 1. Поиск по свойствам элементов коллекции
                var propertyValue = propertyToCheck.PropertyGetter(objToCheck);
                if (propertyToCheck.ListItemPropertyGetter != null)
                {
                    // NOTE: Полагаем, что тип свойства реализует и IList<T>, и IList, хотя формально требуем только IList<T>
                    return propertyToCheck.MatchListPropertyGenericMethod(propertyToCheck, matchesContainer, searchToken, propertyValue);
                    //return MatchListPropertyGeneric(propertyToCheck, matchesContainer, searchToken, propertyValue);
                }

                // 2. Поиск по коллекции (содержит непосредственно данные для поиска)
                var valuesList = propertyValue as IList;
                if (valuesList != null)
                {
                    int sum = 0;
                    for (var i = 0; i < valuesList.Count; i++)
                    {
                        var listItem = valuesList[i];
                        if (propertyToCheck.SearchMethod(listItem, searchToken))
                            sum += AddMatch(matchesContainer, propertyToCheck, listItem);
                    }
                    return sum;
                }

                var collection = propertyValue as ICollection;
                if (collection != null && collection.Count == 0)
                    return 0;

                // NOTE: Поиск по IEnumerable может сильно сказаться на производительности 
                //       при переборе коротких последовательностей (в среднем по 0 или 1 элементу)
                //       из-за накладных расходов на GetEnumerator/MoveNext/Dispose.
                //       Желательно использовать списки с поддержкой перебора по индексу (IList).
                var enumerable = ((IEnumerable)propertyValue).Cast<object>();
                return enumerable.Sum(c => propertyToCheck.SearchMethod(c, searchToken) ? AddMatch(matchesContainer, propertyToCheck, c) : 0);
            }

            private static int MatchListPropertyGeneric<TItem>(SearcherPropertyInfo<TObj> propertyToCheck, SearcherMatchesContainer<TObj> matchesContainer, SearcherToken searchToken, object propertyValue)
            {
                var itemsList = (IList<TItem>)propertyValue;
                int sum = 0;
                for (var i = 0; i < itemsList.Count; i++)
                {
                    var listItem = propertyToCheck.ListItemPropertyGetter(itemsList[i]);
                    if (propertyToCheck.SearchMethod(listItem, searchToken))
                        sum += AddMatch(matchesContainer, propertyToCheck, listItem);
                }
                return sum;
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
