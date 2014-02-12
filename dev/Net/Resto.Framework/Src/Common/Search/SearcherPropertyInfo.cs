using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using JetBrains.Annotations;

namespace Resto.Framework.Common.Search
{
    /// <summary>
    /// Пара &lt;<see cref="PropertyGetter"/> свойство, <see cref="Mode"/> критерий поиска&gt;. Создаётся при
    /// вызове <see cref="SearcherAlgorithm{TObj}.AddProperty{TProp}(System.Func{TObj,TProp},Resto.Framework.Common.Search.SearcherPropertyMode,System.Windows.DependencyProperty[])"/>.
    /// </summary>
    internal sealed class SearcherPropertyInfo<TObj>
    {
        #region Properties

        public Func<TObj, object> PropertyGetter { get; private set; }
        public Func<object, object> ListItemPropertyGetter { get; private set; }
        public Type ListItemType { get; private set; }
        public string SearchPropertyKey { get; private set; }
        public SearcherPropertyMode Mode { get; private set; }
        public string Format { get; private set; }
        public Type Type { get; private set; }
        public DependencyProperty[][] PropertyChains { get; private set; }

        public Func<object, SearcherToken, bool> SearchMethod { get; private set; }
        public Func<TObj, SearcherPropertyInfo<TObj>, SearcherMatchesContainer<TObj>, SearcherToken, bool> MatchMethod { get; private set; }
        public Func<SearcherPropertyInfo<TObj>, SearcherMatchesContainer<TObj>, SearcherToken, object, bool> MatchListPropertyGenericMethod { get; private set; }

        #endregion

        #region Ctors

        private SearcherPropertyInfo(Func<TObj, object> propertyGetter, string searchPropertyKey, SearcherPropertyMode mode, string format, Type type,
                                     DependencyProperty[][] propertyChains)
        {
            PropertyGetter = propertyGetter;
            SearchPropertyKey = searchPropertyKey;
            Mode = mode;
            Format = format;
            Type = type;
            PropertyChains = propertyChains;
        }

        private SearcherPropertyInfo(Func<TObj, object> propertyGetter, Func<object, object> listItemPropertyGetter, Type listItemType, string searchPropertyKey,
                                    SearcherPropertyMode mode, string format, Type type, DependencyProperty[][] propertyChains)
        {
            PropertyGetter = propertyGetter;
            ListItemPropertyGetter = listItemPropertyGetter;
            ListItemType = listItemType;
            SearchPropertyKey = searchPropertyKey;
            Mode = mode;
            Format = format;
            Type = type;
            PropertyChains = propertyChains;
        }

        #endregion

        #region Factory methods

        [NotNull]
        public static SearcherPropertyInfo<TObj> CreateSingleSearcherPropertyInfo<TProp>(Func<TObj, TProp> propertyGetter, string searchPropertyKey,
            SearcherPropertyMode mode, string format, DependencyProperty[][] propertyChains)
        {
            return new SearcherPropertyInfo<TObj>(
                obj => propertyGetter(obj),
                searchPropertyKey,
                mode,
                format,
                !mode.Contains(SearcherPropertyMode.List) ? typeof(TProp) : GetIEnumerableTypeArgument(typeof(TProp)),
                propertyChains);
        }

        [NotNull]
        public static SearcherPropertyInfo<TObj> CreateListSearcherPropertyInfo<TItem, TValue>(Func<TObj, IList<TItem>> propertyExpr, Func<TItem, TValue> listItemPropertyExpr,
            string searchPropertyKey, SearcherPropertyMode mode, string format, DependencyProperty[][] propertyChains)
        {
            return new SearcherPropertyInfo<TObj>(
                propertyExpr,
                obj => listItemPropertyExpr((TItem)obj),
                typeof(TItem),
                searchPropertyKey,
                mode | SearcherPropertyMode.List,
                format,
                typeof(TValue),
                propertyChains);
        }

        #endregion

        public void Freeze(Func<object, SearcherToken, bool> searchMethod, 
                                  Func<TObj, SearcherPropertyInfo<TObj>, SearcherMatchesContainer<TObj>, SearcherToken, bool> matchMethod, 
                                  Func<SearcherPropertyInfo<TObj>, SearcherMatchesContainer<TObj>, SearcherToken, object, bool> matchListPropertyGenericMethod)
        {
            SearchMethod = searchMethod;
            MatchMethod = matchMethod;
            MatchListPropertyGenericMethod = matchListPropertyGenericMethod;
        }

        #region Helper methods

        private static Type GetIEnumerableTypeArgument(Type propertyEnumerableType)
        {
            return propertyEnumerableType
                .GetInterfaces()
                .StartWith(propertyEnumerableType)
                .First(t => t.IsGenericType && t.GetGenericTypeDefinition() == typeof(IEnumerable<>))
                .GetGenericArguments()
                .Single();
        }

        #endregion
    }
}
