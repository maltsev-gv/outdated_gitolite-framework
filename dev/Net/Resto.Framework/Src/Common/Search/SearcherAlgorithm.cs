using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Windows;
using log4net;
using Expression = System.Linq.Expressions.Expression;

// TODO <ap> priotize exact needle matches
// ReSharper disable InvokeAsExtensionMethod
// ReSharper disable AssignNullToNotNullAttribute
#pragma warning disable 1574
namespace Resto.Framework.Common.Search
{
    /// <summary>
    /// Алгоритм, определяющий критерии соответствия объектов класса <typeparamref name="TObj"/> поисковой строке.
    /// </summary>
    /// <typeparam name="TObj"></typeparam>
    public partial class SearcherAlgorithm<TObj>
    {
        private static ILog Log { get { return LogFactory.Instance.GetLogger(typeof(SearcherAlgorithm<TObj>)); } }
        private static readonly CompareInfo Comparer = CultureInfo.CurrentCulture.CompareInfo;

        private readonly List<SearcherPropertyInfo> properties = new List<SearcherPropertyInfo>();
        private Func<TObj, SearcherNeedle<TObj>, bool> algorithmCheck;
        private Func<TObj, SearcherNeedle<TObj>, SearcherMatch<TObj>, bool> algorithmMatch;
        internal bool NeedParseDecimal { get; private set; }
        internal bool NeedParseDigits { get; private set; }

        private static readonly ParameterExpression paramObj = Expression.Parameter(typeof(TObj), "obj");
        private static readonly ParameterExpression paramNeedle = Expression.Parameter(typeof(SearcherNeedle<TObj>), "needle");
        private static readonly ParameterExpression paramMatch = Expression.Parameter(typeof(SearcherMatch<TObj>), "match");

        private static readonly List<Type> StringTypes = new List<Type> {
            typeof(string), typeof(char)
        };
        private static readonly List<Type> DecimalTypes = new List<Type> {
            typeof(decimal), typeof(char), typeof(sbyte), typeof(byte), typeof(short), typeof(ushort),
            typeof(int), typeof(uint), typeof(long), typeof(ulong), typeof(float), typeof(double)
        };
        private static readonly List<IAlgorithmCompiler> algorithmCompilers = new List<IAlgorithmCompiler> {
            new AlgorithmCompiler<string> {
                SearchMethods = new Dictionary<SearcherPropertyMode, MethodInfo> {
                    { SearcherPropertyMode.StringInclude, GetStaticMethodInfo(() => SearchStringInclude(null, null)) },
                    { SearcherPropertyMode.StringStartsWith, GetStaticMethodInfo(() => SearchStringStartsWith(null, null)) },
                    { SearcherPropertyMode.StringDigitsInclude, GetStaticMethodInfo(() => SearchStringDigitsInclude(null, null)) },
                },
                PropFilter = (mode, type) => StringTypes.Contains(type),
                IsActive = needle => !needle.IsDecimal,
                ConvertedTypes = StringTypes.Except(typeof(string).AsSequence()).ToList(),
            },
            new AlgorithmCompiler<decimal> {
                SearchMethods = new Dictionary<SearcherPropertyMode, MethodInfo> {
                    { SearcherPropertyMode.DecimalEquals, GetStaticMethodInfo(() => SearchDecimalEquals(0m, null)) },
                    { SearcherPropertyMode.DecimalStartsWith, GetStaticMethodInfo(() => SearchDecimalStartsWith(0m, null)) },
                    { SearcherPropertyMode.StringInclude, GetStaticMethodInfo(() => SearchStringInclude(null, null)) },
                    { SearcherPropertyMode.StringStartsWith, GetStaticMethodInfo(() => SearchStringStartsWith(null, null)) },
                    { SearcherPropertyMode.StringDigitsInclude, GetStaticMethodInfo(() => SearchStringDigitsInclude(null, null)) },
                },
                PropFilter = (mode, type) => DecimalTypes.Contains(type) ||
                    (!mode.Contains(SearcherMode.IgnoreStringPropertiesOnDecimalSearch) && StringTypes.Contains(type)),
                IsActive = needle => needle.IsDecimal,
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
        /// <param name="depProp">Dependency свойство, от которого зависит выражение.
        /// Например, для <c>o => o.PathToProp.ToString()</c> класса <c>O</c> это <c>O.PathToPropProperty</c>.</param>
        /// <returns><c>this</c></returns>
        public SearcherAlgorithm<TObj> AddProperty<TProp>(Expression<Func<TObj, TProp>> propertyExpr, SearcherPropertyMode mode, params DependencyProperty[] depProp)
        {
            return AddProperty(propertyExpr, mode, null, depProp);
        }

        public SearcherAlgorithm<TObj> AddProperty<TProp>(Expression<Func<TObj, TProp>> propertyExpr, SearcherPropertyMode mode, string format, params DependencyProperty[] depProp)
        {
            return AddProperty(propertyExpr, null, mode, format, depProp);
        }

        public SearcherAlgorithm<TObj> AddProperty<TProp>(Expression<Func<TObj, TProp>> propertyExpr, string propertyKey, SearcherPropertyMode mode, string format, params DependencyProperty[] depProp)
        {
            properties.Add(new SearcherPropertyInfo { Expression = propertyExpr, SearchPropertyKey = propertyKey, Mode = mode, Format = format, PropertyChains = new[] { depProp } });
            return this;
        }

        /// <summary>
        /// Скомпилировать алгоритм. Должен быть вызван после добавления критериев для
        /// свойств (<see cref="AddProperty{TProp}"/>) или изменения параметров поиска (<see cref="Mode"/>).
        /// </summary>
        /// <returns><c>this</c></returns>
        public SearcherAlgorithm<TObj> Compile()
        {
            NeedParseDecimal = properties.Any(prop => prop.Mode.Contains(SearcherPropertyMode.DecimalModes));
            NeedParseDigits = properties.Any(prop => prop.Mode.Contains(SearcherPropertyMode.StringDigitsInclude));

            var exprAlgCheck = ConstructAlgorithmCheck();
            algorithmCheck = Expression.Lambda<Func<TObj, SearcherNeedle<TObj>, bool>>(exprAlgCheck, paramObj, paramNeedle).Compile();
            Log.DebugFormat("Compiled search algorithm for {0} (check): {1}", typeof(TObj).Name, exprAlgCheck);
            var exprAlgMatch = ConstructAlgorithmMatch();
            algorithmMatch = Expression.Lambda<Func<TObj, SearcherNeedle<TObj>, SearcherMatch<TObj>, bool>>(exprAlgMatch, paramObj, paramNeedle, paramMatch).Compile();
            Log.DebugFormat("Compiled search algorithm for {0} (match): {1}", typeof(TObj).Name, exprAlgMatch);

            return this;
        }

        public IEnumerable<DependencyProperty[]> GetPropertyChains()
        {
            return properties.Where(prop => prop.PropertyChains != null).SelectMany(prop => prop.PropertyChains);
        }

        private Expression ConstructAlgorithmCheck()
        {
            return algorithmCompilers
                .Select(compiler => new { compiler.IsActive, Expression = compiler.ConstructCheck(this) })
                .Aggregate(
                (Expression)Expression.Constant(false),
                (expr, compiler) => Expression.Condition(
                    compiler.IsActive.CloneAndReplaceParam(paramNeedle),
                    compiler.Expression,
                    expr
                    )
                );
        }

        private Expression ConstructAlgorithmMatch()
        {
            // TODO Our dreams of C# 4.0 will one day come true...
            return Expression.GreaterThan(
                algorithmCompilers
                    .Select(compiler => new { compiler.IsActive, Expression = compiler.ConstructMatch(this) })
                    .Aggregate(
                    (Expression)Expression.Constant(0),
                    (expr, compiler) => Expression.Add(expr,
                        Expression.Condition(
                            compiler.IsActive.CloneAndReplaceParam(paramNeedle),
                            compiler.Expression,
                            Expression.Constant(0)
                            )
                        )
                    ),
                Expression.Constant(0)
                );
        }

        internal bool Check(TObj obj, SearcherNeedle<TObj> needle)
        {
            if (algorithmCheck == null)
                throw new InvalidOperationException("Call Compile method before using.");
            return algorithmCheck(obj, needle);
        }

        internal bool CheckWithMatch(TObj obj, SearcherNeedle<TObj> needle, SearcherMatch<TObj> match)
        {
            if (algorithmMatch == null)
                throw new InvalidOperationException("Call Compile method before using.");
            return algorithmMatch(obj, needle, match);
        }

        #region Search methods
        private static bool SearchStringStartsWith(string haystack, SearcherNeedle<TObj> needle)
        {
            // <ap> WTF? Getting Thread.CurrentThread.CultureInfo takes 35% of time required for IndexOf
            return
                needle.String.Length > 0 &&
                haystack != null &&
                //haystack.StartsWith(needle.String, StringComparison.CurrentCultureIgnoreCase);
                Comparer.IsPrefix(haystack, needle.String, CompareOptions.IgnoreCase);
        }

        private static bool SearchStringInclude(string haystack, SearcherNeedle<TObj> needle)
        {
            return
                needle.String.Length > 0 &&
                haystack != null &&
                //haystack.IndexOf(needle.String, StringComparison.CurrentCultureIgnoreCase) != -1;
                Comparer.IndexOf(haystack, needle.String, CompareOptions.IgnoreCase) != -1;
        }

        // TODO <ap> parse haystack only once depending on needle (create preparsed new{propparsed=prop} object and pass its props?)
        private static bool SearchStringDigitsInclude(string haystack, SearcherNeedle<TObj> needle)
        {
            return
                needle.StringOnlyDigits.Length > 0 &&
                haystack != null &&
                //SearcherUtils.LeaveOnlyDigits(haystack).IndexOf(needle.StringOnlyDigits, StringComparison.Ordinal) != -1;
                Comparer.IndexOf(SearcherUtils.LeaveOnlyDigits(haystack), needle.StringOnlyDigits, CompareOptions.Ordinal) != -1;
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
                : (Math.Sign(haystack) == Math.Sign(needle.Decimal) || Math.Sign(haystack) == 0 || Math.Sign(needle.Decimal) == 0) &&
                    needle.DecimalAbsLower <= Math.Abs(haystack) && Math.Abs(haystack) < needle.DecimalAbsUpper;
        }
        #endregion

        #region Helper methods
        private static MethodInfo GetStaticMethodInfo<TResult>(Expression<Func<TResult>> expr)
        {
            return ((MethodCallExpression)expr.Body).Method;
        }

        private static Type GetIEnumerableType(Type type)
        {
            return type
                .GetInterfaces()
                .StartWith(type)
                .Where(t => t.IsGenericType && t.GetGenericTypeDefinition() == typeof(IEnumerable<>))
                .First();
        }

        private static Type GetIEnumerableTypeArgument(SearcherPropertyInfo prop)
        {
            return GetIEnumerableType(prop.Type).GetGenericArguments().Single();
        }

        private static MethodBase GetGenericMethod(Type type, string name, Type[] typeArgs, Type[] argTypes, BindingFlags flags)
        {
            return Type.DefaultBinder == null ? null : Type.DefaultBinder.SelectMethod(flags, // "Type.DefaultBinder can be null" © stupid ReSharper
                type.GetMethods()
                    .Where(m => m.Name == name)
                    .Where(m => m.GetGenericArguments().Length == typeArgs.Length)
                    .Select(m => m.MakeGenericMethod(typeArgs))
                    .ToArray(),
                argTypes, null);
        }

        private static Expression CallEnumerableMethod<TResult>(Expression<Func<TResult>> expr, Expression collection, LambdaExpression predicate)
        {
            Type enumType = GetIEnumerableType(collection.Type);
            Type elemType = enumType.GetGenericArguments()[0];
            Type predType = typeof(Func<,>).MakeGenericType(predicate.Parameters[0].Type, predicate.Body.Type);

            var method = (MethodInfo)GetGenericMethod(
                ((MethodCallExpression)expr.Body).Method.DeclaringType,
                ((MethodCallExpression)expr.Body).Method.Name,
                new[] { elemType },
                new[] { enumType, predType },
                BindingFlags.Static);
            return Expression.Call(method, Expression.Convert(collection, enumType), predicate);
        }
        #endregion
    }
}
