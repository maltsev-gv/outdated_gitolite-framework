using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

// ReSharper disable AssignNullToNotNullAttribute
// ReSharper disable InvokeAsExtensionMethod
namespace Resto.Framework.Common.Search
{
    public partial class SearcherAlgorithm<TObj>
    {
        /// <summary>
        /// Компилятор части алгоритма, соответствующей обработке частей запросов <see cref="SearcherNeedle{TObj}"/> типа <typeparam name="TNeedle"/>.
        /// В текущей реализации в зависимости от значения <see cref="SearcherNeedle{TObj}.IsDecimal"/> используются строковая или
        /// цифровая реализация.
        /// </summary>
        private class AlgorithmCompiler<TNeedle> : IAlgorithmCompiler
        {
            // ReSharper disable MemberCanBePrivate.Local
            public Dictionary<SearcherPropertyMode, MethodInfo> SearchMethods { get; set; }
            public Func<SearcherMode, Type, bool> PropFilter { get; set; }
            public Expression<Func<SearcherNeedle<TObj>, bool>> IsActive { get; set; }
            public List<Type> ConvertedTypes { get; set; }
            // ReSharper restore MemberCanBePrivate.Local

            public Expression ConstructCheck(SearcherAlgorithm<TObj> alg)
            {
                return alg.properties
                    .Where(prop =>
                        !prop.Mode.Contains(SearcherPropertyMode.List) && PropFilter(alg.Mode, prop.Type) ||
                        prop.Mode.Contains(SearcherPropertyMode.List) && PropFilter(alg.Mode, GetIEnumerableTypeArgument(prop)))
                    .Aggregate(
                    (Expression)Expression.Constant(false),
                    (expr, prop) => Expression.OrElse(
                        expr,
                        prop.Mode.Contains(SearcherPropertyMode.List)
                            ? ConstructCheckListProperty(prop)
                            : ConstructCheckSingleProperty(prop)
                        )
                    );
            }

            private Expression ConstructCheckListProperty(SearcherPropertyInfo prop)
            {
                var paramItem = Expression.Parameter(GetIEnumerableTypeArgument(prop), "item");
                var expression = CallEnumerableMethod(
                    () => Enumerable.Any<object>(null, null),
                    prop.Expression.CloneAndReplaceParam(paramObj),
                    Expression.Lambda(
                        Expression.Call(
                            SearchMethods[prop.Mode & SearcherPropertyMode.AllModes],
                            ConvertedTypes.Contains(paramItem.Type)
                                ? Expression.Convert(paramItem, typeof(TNeedle))
                                : (Expression)paramItem,
                            paramNeedle
                            ),
                        paramItem
                        )
                    );
                return expression;
            }

            private Expression ConstructCheckSingleProperty(SearcherPropertyInfo prop)
            {
                return Expression.Call(
                    SearchMethods[prop.Mode & SearcherPropertyMode.AllModes],
                    ConvertedTypes.Contains(prop.Expression.Body.Type)
                        ? Expression.Convert(prop.Expression.CloneAndReplaceParam(paramObj), typeof(TNeedle))
                        : prop.Expression.CloneAndReplaceParam(paramObj),
                    paramNeedle
                    );
            }

            public Expression ConstructMatch(SearcherAlgorithm<TObj> alg)
            {
                return alg.properties
                    .Where(prop =>
                        !prop.Mode.Contains(SearcherPropertyMode.List) && PropFilter(alg.Mode, prop.Type) ||
                        prop.Mode.Contains(SearcherPropertyMode.List) && PropFilter(alg.Mode, GetIEnumerableTypeArgument(prop)))
                    .Aggregate(
                    (Expression)Expression.Constant(0),
                    (expr, prop) => Expression.Add(expr,
                        prop.Mode.Contains(SearcherPropertyMode.List)
                            ? ConstructMatchListProperty(prop)
                            : ConstructMatchSingleProperty(prop)
                        )
                    );
            }

            private Expression ConstructMatchListProperty(SearcherPropertyInfo prop)
            {
                var paramItem = Expression.Parameter(GetIEnumerableTypeArgument(prop), "item");
                var expression = CallEnumerableMethod(
                    () => Enumerable.Sum<object>(null, o => 0),
                    prop.Expression.CloneAndReplaceParam(paramObj),
                    Expression.Lambda(
                        ConstructAddMatchIf(
                            Expression.Call(
                                SearchMethods[prop.Mode & SearcherPropertyMode.AllModes],
                                ConvertedTypes.Contains(paramItem.Type)
                                    ? Expression.Convert(paramItem, typeof(TNeedle))
                                    : (Expression)paramItem,
                                paramNeedle
                                ),
                            paramItem,
                            prop
                            ),
                        paramItem
                        )
                    );
                return expression;
            }

            private Expression ConstructMatchSingleProperty(SearcherPropertyInfo prop)
            {
                return ConstructAddMatchIf(
                    Expression.Call(
                        SearchMethods[prop.Mode & SearcherPropertyMode.AllModes],
                        ConvertedTypes.Contains(prop.Expression.Body.Type)
                            ? Expression.Convert(prop.Expression.CloneAndReplaceParam(paramObj), typeof(TNeedle))
                            : prop.Expression.CloneAndReplaceParam(paramObj),
                        paramNeedle
                        ),
                    prop.Expression.CloneAndReplaceParam(paramObj),
                    prop
                    );
            }

            private static Expression ConstructAddMatchIf(Expression exprCondition, Expression exprValue, SearcherPropertyInfo prop)
            {
                return Expression.Condition(
                    exprCondition,
                    Expression.Call(
                        GetStaticMethodInfo(() => AddMatch(null, null, null)),
                        paramMatch,
                        Expression.Constant(prop),
                        Expression.Convert(
                            exprValue,
                            typeof(object)
                            )
                        ),
                    Expression.Constant(0)
                    );
            }

            private static int AddMatch(SearcherMatch<TObj> match, SearcherPropertyInfo prop, object propValue)
            {
                match.AddMatch(new SearcherMatchItem(prop, propValue));
                return 1;
            }
        }
    }
}
