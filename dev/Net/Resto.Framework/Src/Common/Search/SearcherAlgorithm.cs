using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Windows;
using log4net;
using Expression = System.Linq.Expressions.Expression;

#pragma warning disable 1574
// TODO <ap> priotize exact needle matches
namespace Resto.Framework.Common.Search
{
    /// <summary>
    /// Алгоритм, определяющий критерии соответствия объектов класса <typeparamref name="TObj"/> поисковой строке.
    /// </summary>
    /// <typeparam name="TObj"></typeparam>
    public class SearcherAlgorithm<TObj>
    {
        private static ILog Log { get { return LogFactory.Instance.GetLogger(typeof(SearcherAlgorithm<TObj>)); } }

        private readonly List<SearcherPropertyOptions> properties = new List<SearcherPropertyOptions>();
        private Func<TObj, SearcherNeedle<TObj>, bool> algorithm;
        internal bool NeedParseDecimal { get; private set; }
        internal bool NeedParseDigits { get; private set; }

        private static readonly ParameterExpression paramObj = Expression.Parameter(typeof(TObj), "obj");
        private static readonly ParameterExpression paramNeedle = Expression.Parameter(typeof(SearcherNeedle<TObj>), "needle");

        private static readonly List<Type> StringTypes = new List<Type> {
            typeof(string), typeof(char)
        };
        private static readonly List<Type> DecimalTypes = new List<Type> {
            typeof(decimal), typeof(char), typeof(sbyte), typeof(byte), typeof(short), typeof(ushort),
            typeof(int), typeof(uint), typeof(long), typeof(ulong), typeof(float), typeof(double)
        };
        private static readonly List<AlgorithmCompiler> algorithmCompilers = new List<AlgorithmCompiler> {
            new AlgorithmCompiler { // string search
                SearchMethods = new Dictionary<SearcherPropertyMode, MethodInfo> {
                    { SearcherPropertyMode.StringInclude, GetStaticMethodInfo(() => SearchStringInclude(null, null)) },
                    { SearcherPropertyMode.StringDigitsInclude, GetStaticMethodInfo(() => SearchStringDigitsInclude(null, null)) },
                },
                PropFilter = (mode, prop) => StringTypes.Contains(prop.Type),
                IsActive = needle => !needle.IsDecimal,
                ConvertedTypes = StringTypes.Except(typeof(string).AsSequence()).ToList(),
            },
            new AlgorithmCompiler { // decimal search
                SearchMethods = new Dictionary<SearcherPropertyMode, MethodInfo> {
                    { SearcherPropertyMode.DecimalEquals, GetStaticMethodInfo(() => SearchDecimalEquals(0m, null)) },
                    { SearcherPropertyMode.DecimalStartsWith, GetStaticMethodInfo(() => SearchDecimalStartsWith(0m, null)) },
                    { SearcherPropertyMode.StringInclude, GetStaticMethodInfo(() => SearchStringInclude(null, null)) },
                    { SearcherPropertyMode.StringDigitsInclude, GetStaticMethodInfo(() => SearchStringDigitsInclude(null, null)) },
                },
                PropFilter = (mode, prop) => DecimalTypes.Contains(prop.Type) ||
                    (!mode.Contains(SearcherMode.IgnoreStringPropertiesOnDecimalSearch) && StringTypes.Contains(prop.Type)),
                IsActive = needle => needle.IsDecimal,
                NativeType = typeof(decimal),
                ConvertedTypes = DecimalTypes.Except(typeof(decimal).AsSequence()).ToList(),
            }
        };

        /// <summary>
        /// Параметры поиска.
        /// </summary>
        public SearcherMode Mode { get; set; }

        public SearcherAlgorithm()
        {
        }

        /// <summary>
        /// Добавить критерий поиска <paramref name="mode"/> для свойства <paramref name="propertyExpr"/>.
        /// </summary>
        /// <typeparam name="TProp">Тип свойства, для которого добавляется критерий.</typeparam>
        /// <param name="propertyExpr">Лямбда-выражение, определяющее путь к свойству. Например, <c>o => o.Path.To().Property</c>.
        /// Если используются методы, то их вызовы не должны зависеть ни от чего, кроме значений свойств, иначе подписка
        /// на dependency свойства не будет работать.</param>
        /// <param name="mode">Критерий для поиска.</param>
        /// <param name="depPropChains">Цепочки dependency свойств, от которых зависит выражение.
        /// Например, для <c>o => o.Path.ToProp.ToString() + o.Other.StringProp</c> класса <c>O</c>
        /// это <c>new [ new [ O.PathProperty, O.ToPropProperty ] , new [ O.OtherProperty, O.StringPropProperty ] ]</c>.</param>
        /// <returns><c>this</c></returns>
        public SearcherAlgorithm<TObj> AddProperty<TProp>(Expression<Func<TObj, TProp>> propertyExpr, SearcherPropertyMode mode, params DependencyProperty[][] depPropChains)
        {
            properties.Add(new SearcherPropertyOptions { Expression = propertyExpr, Mode = mode, PropertyChains = depPropChains });
            return this;
        }

        public SearcherAlgorithm<TObj> AddProperty<TProp>(Expression<Func<TObj, TProp>> propertyExpr, SearcherPropertyMode mode, params DependencyProperty[] depProp)
        {
            properties.Add(new SearcherPropertyOptions { Expression = propertyExpr, Mode = mode, PropertyChains = new[] { depProp } });
            return this;
        }

        public SearcherAlgorithm<TObj> AddProperty<TProp>(Expression<Func<TObj, TProp>> propertyExpr, SearcherPropertyMode mode)
        {
            properties.Add(new SearcherPropertyOptions { Expression = propertyExpr, Mode = mode, PropertyChains = new DependencyProperty[0][] });
            return this;
        }

        /// <summary>
        /// Скомпилировать алгоритм. Должен быть вызван после добавления критериев для
        /// свойств (<see cref="AddProperty{TProp}"/>) или изменения параметров поиска (<see cref="Mode"/>).
        /// </summary>
        /// <returns><c>this</c></returns>
        public SearcherAlgorithm<TObj> Compile()
        {
            NeedParseDecimal = properties.Any(prop => prop.Mode.Contains(SearcherPropertyMode.DecimalOptions));
            NeedParseDigits = properties.Any(prop => prop.Mode.Contains(SearcherPropertyMode.StringDigitsInclude));

            var exprAlg = ConstructAlgorithm();
            algorithm = Expression.Lambda<Func<TObj, SearcherNeedle<TObj>, bool>>(exprAlg, paramObj, paramNeedle).Compile();
            Log.DebugFormat("Compiled search algorithm: {0}", exprAlg);

            return this;
        }

        public IEnumerable<DependencyProperty[]> GetPropertyChains()
        {
            return properties.SelectMany(prop => prop.PropertyChains);
        }

        private Expression ConstructAlgorithm()
        {
            return algorithmCompilers
                .Select(compiler => new { compiler.IsActive, Expression = compiler.Construct(this) })
                .Aggregate(
                (Expression)Expression.Constant(false),
                (expr, compiler) => Expression.Condition(
                    compiler.IsActive.Body.CloneAndReplaceParam(compiler.IsActive.Parameters.Single(), paramNeedle),
                    compiler.Expression,
                    expr
                    )
                );
        }

        internal bool Match(TObj obj, SearcherNeedle<TObj> needle)
        {
            if (algorithm == null)
                throw new InvalidOperationException("Call Compile method before using.");
            return algorithm(obj, needle);
        }

        #region Search methods
        private static bool SearchStringInclude(string haystack, SearcherNeedle<TObj> needle)
        {
            return
                needle.String.Length > 0 &&
                haystack != null &&
                haystack.IndexOf(needle.String, StringComparison.CurrentCultureIgnoreCase) != -1;
        }

        // TODO <ap> parse haystack only once depending on needle (create preparsed new{propparsed=prop} object and pass its props?)
        private static bool SearchStringDigitsInclude(string haystack, SearcherNeedle<TObj> needle)
        {
            return
                needle.StringOnlyDigits.Length > 0 &&
                haystack != null &&
                SearcherUtils.LeaveOnlyDigits(haystack).IndexOf(needle.StringOnlyDigits, StringComparison.Ordinal) != -1;
        }

        private static bool SearchDecimalEquals(decimal haystack, SearcherNeedle<TObj> needle)
        {
            return haystack == needle.Decimal;
        }

        // TODO <ap> parse haystack only once depending on needle
        private static bool SearchDecimalStartsWith(decimal haystack, SearcherNeedle<TObj> needle)
        {
            return needle.DecimalAbsLower == needle.DecimalAbsUpper
                ? haystack == needle.Decimal
                : Math.Sign(haystack) == Math.Sign(needle.Decimal) &&
                    needle.DecimalAbsLower <= Math.Abs(haystack) && Math.Abs(haystack) < needle.DecimalAbsUpper;
        }
        #endregion

        #region Helper methods
        private static MethodInfo GetStaticMethodInfo(Expression<Func<bool>> expr)
        {
            return typeof(SearcherAlgorithm<TObj>).GetMethod(
                ((MethodCallExpression)expr.Body).Method.Name, BindingFlags.NonPublic | BindingFlags.Static);
        }
        #endregion

        /// <summary>
        /// Пара &lt;свойство <see cref="Expression"/> — критерий поиска <see cref="Mode"/>&gt;. Создаётся при
        /// вызове <see cref="SearcherAlgorithm{TObj}.AddProperty{TProp}"/>.
        /// </summary>
        private class SearcherPropertyOptions
        {
            public LambdaExpression Expression { get; set; }
            public SearcherPropertyMode Mode { get; set; }
            public Type Type { get { return Expression.Body.Type; } }
            public DependencyProperty[][] PropertyChains { get; set; }
        }

        /// <summary>
        /// Компилятор части алгоритма, соответствующей обработке частей запросов <see cref="SearcherNeedle{TObj}"/> определённого типа.
        /// В текущей реализации в зависимости от значения <see cref="SearcherNeedle{TObj}.IsDecimal"/> используются строковая или
        /// цифровая реализация.
        /// </summary>
        private class AlgorithmCompiler
        {
            // ReSharper disable MemberCanBePrivate.Local
            public Dictionary<SearcherPropertyMode, MethodInfo> SearchMethods { get; set; }
            public Func<SearcherMode, SearcherPropertyOptions, bool> PropFilter { get; set; }
            public Expression<Func<SearcherNeedle<TObj>, bool>> IsActive { get; set; }
            public List<Type> ConvertedTypes { get; set; }
            public Type NativeType { get; set; }
            // ReSharper restore MemberCanBePrivate.Local

            public Expression Construct(SearcherAlgorithm<TObj> alg)
            {
                Expression exprAlg = alg.properties
                    .Where(prop => PropFilter(alg.Mode, prop))
                    .Aggregate(
                    (Expression)Expression.Constant(false),
                    (expr, prop) => Expression.Or(
                        expr,
                        Expression.Call(
                            SearchMethods[prop.Mode],
                            ConvertedTypes.Contains(prop.Expression.Body.Type)
                                ? Expression.Convert(
                                    prop.Expression.Body.CloneAndReplaceParam(prop.Expression.Parameters.Single(), paramObj),
                                    NativeType
                                    )
                                : prop.Expression.Body.CloneAndReplaceParam(prop.Expression.Parameters.Single(), paramObj),
                            paramNeedle
                            )
                        )
                    );
                return exprAlg;
            }
        }
    }
}
