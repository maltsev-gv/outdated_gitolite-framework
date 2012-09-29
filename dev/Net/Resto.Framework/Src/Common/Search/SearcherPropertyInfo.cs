using System;
using System.Linq.Expressions;
using System.Windows;

namespace Resto.Framework.Common.Search
{
    /// <summary>
    /// Пара &lt;<see cref="Expression"/> свойство, <see cref="Mode"/> критерий поиска&gt;. Создаётся при
    /// вызове <see cref="SearcherAlgorithm{TObj}.AddProperty{TProp}(Expression{Func{TObj,TProp}},SearcherPropertyMode,DependencyProperty[])"/>.
    /// </summary>
    internal class SearcherPropertyInfo<TObj>
    {
        public Func<TObj, object> PropertyGetter { get; set; }
        public Func<object, object> ListItemPropertyGetter { get; set; }
        public string SearchPropertyKey { get; set; }
        public SearcherPropertyMode Mode { get; set; }
        public string Format { get; set; }
        public Type Type { get; set; }
        public DependencyProperty[][] PropertyChains { get; set; }
    }
}
