using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using JetBrains.Annotations;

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

            private static bool CheckSingleProperty(TObj objToCheck, SearcherPropertyInfo<TObj> propertyToCheck, SearcherToken searchToken)
            {
                var propertyValue = propertyToCheck.PropertyGetter(objToCheck);
                return propertyToCheck.SearchMethod(propertyValue, searchToken);
            }

            private static bool CheckListProperty(TObj objectToCheck, SearcherPropertyInfo<TObj> propertyToCheck, SearcherToken searchToken)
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

            public bool Match(TObj objectToMatch, SearcherMatchesContainer<TObj> matchesContainer, SearcherToken searchToken)
            {
                CheckFreezed();

                var isMatch = false;
                for (var i = 0; i < activeProperties.Length; i++)
                {
                    var activeProperty = activeProperties[i];
                    isMatch = activeProperty.MatchMethod(objectToMatch, activeProperty, matchesContainer, searchToken) || isMatch;
                }
                return isMatch;
            }

            private SearcherPropertyInfo<TObj>[] activeProperties;

            public void Freeze(SearcherAlgorithm<TObj> algorithm)
            {
                activeProperties = algorithm.properties
                                            .Where(prop => PropFilter(algorithm.Mode, prop.Type, prop.Mode))
                                            .Do(prop => 
                                                prop.Freeze(SearchMethods[prop.Mode & SearcherPropertyMode.AllModes],
                                                            prop.Mode.Contains(SearcherPropertyMode.List)
                                                                ? MatchListProperty
                                                                : (Func<TObj, SearcherPropertyInfo<TObj>, SearcherMatchesContainer<TObj>, SearcherToken, bool>)MatchSingleProperty,
                                                            prop.ListItemPropertyGetter == null
                                                                ? null
                                                                : (Func<SearcherPropertyInfo<TObj>, SearcherMatchesContainer<TObj>, SearcherToken, object, bool>)
                                                                  Delegate.CreateDelegate(
                                                                      typeof (Func<SearcherPropertyInfo<TObj>, SearcherMatchesContainer<TObj>, SearcherToken, object, bool>),
                                                                      GetType()
                                                                          .GetMethod("MatchListPropertyGeneric", BindingFlags.Static | BindingFlags.NonPublic)
                                                                          .MakeGenericMethod(prop.ListItemType))
                                                           )
                                               )
                                               .ToArray();
            }

            private static bool MatchSingleProperty(TObj objToCheck, SearcherPropertyInfo<TObj> propertyToCheck,
                                            SearcherMatchesContainer<TObj> matchesContainer, SearcherToken searchToken)
            {
                var property = propertyToCheck.PropertyGetter(objToCheck);
                return propertyToCheck.SearchMethod(property, searchToken) && AddMatch(matchesContainer, propertyToCheck, property);
            }

            private static bool MatchListProperty(TObj objToCheck, SearcherPropertyInfo<TObj> propertyToCheck,
                                            SearcherMatchesContainer<TObj> matchesContainer, SearcherToken searchToken)
            {
                // TODO: Выполнить рефакторинг, заменив все возможные виды доступа к данным для поиска 
                //       из методов MatchListProperty и MatchSingleProperty на набор обобщённых классов с общим интерфейсом.
                //       Это позволит избавиться от лишних приведений типов, от требования реализовывать IList и от условной логики

                // 1. Поиск по свойствам элементов коллекции
                var propertyValue = propertyToCheck.PropertyGetter(objToCheck);
                if (propertyToCheck.ListItemPropertyGetter != null)
                {
                    return propertyToCheck.MatchListPropertyGenericMethod(propertyToCheck, matchesContainer, searchToken, propertyValue);
                }

                // 2. Поиск по коллекции (содержит непосредственно данные для поиска)
                // NOTE: Полагаем, что тип свойства реализует и IList<T>, и IList, хотя формально требуем только IList<T>
                var valuesList = propertyValue as IList;
                if (valuesList != null)
                {
                    var isMatch = false;
                    for (var i = 0; i < valuesList.Count; i++)
                    {
                        var listItem = valuesList[i];
                        if (propertyToCheck.SearchMethod(listItem, searchToken))
                            isMatch = AddMatch(matchesContainer, propertyToCheck, listItem) || isMatch;
                    }
                    return isMatch;
                }

                var collection = propertyValue as ICollection;
                if (collection != null && collection.Count == 0)
                    return false;

                // NOTE: Поиск по IEnumerable может сильно сказаться на производительности 
                //       при переборе коротких последовательностей (в среднем по 0 или 1 элементу)
                //       из-за накладных расходов на GetEnumerator/MoveNext/Dispose.
                //       Желательно использовать списки с поддержкой перебора по индексу (IList).
                var enumerable = ((IEnumerable)propertyValue).Cast<object>();
                return enumerable.Any(c => propertyToCheck.SearchMethod(c, searchToken) && AddMatch(matchesContainer, propertyToCheck, c));
            }

            [UsedImplicitly]
            private static bool MatchListPropertyGeneric<TItem>(SearcherPropertyInfo<TObj> propertyToCheck, SearcherMatchesContainer<TObj> matchesContainer, SearcherToken searchToken, object propertyValue)
            {
                var valuesList = (IList<TItem>)propertyValue;
                var isMatch = false;
                for (var i = 0; i < valuesList.Count; i++)
                {
                    var listItem = propertyToCheck.ListItemPropertyGetter(valuesList[i]);
                    if (propertyToCheck.SearchMethod(listItem, searchToken))
                        isMatch = AddMatch(matchesContainer, propertyToCheck, listItem) || isMatch;
                }
                return isMatch;
            }

            private static bool AddMatch(SearcherMatchesContainer<TObj> matchesContainer, SearcherPropertyInfo<TObj> prop, object propValue)
            {
                matchesContainer.AddMatch(new SearcherMatchItem<TObj>(prop, propValue));
                return true;
            }

            private void CheckFreezed()
            {
                if (activeProperties == null)
                    throw new InvalidOperationException("Algorithm compiled should be freezed in search process.");
            }
        }
    }
}
