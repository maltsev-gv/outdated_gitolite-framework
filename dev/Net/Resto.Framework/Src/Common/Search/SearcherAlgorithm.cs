using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using Resto.Framework.Common.Phone;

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
    public sealed partial class SearcherAlgorithm<TObj>
    {
        private static readonly CompareInfo Comparer = CultureInfo.CurrentCulture.CompareInfo;

        private readonly List<SearcherPropertyInfo<TObj>> properties = new List<SearcherPropertyInfo<TObj>>();
        internal bool NeedParseDecimal { get; private set; }
        internal bool NeedParseDigits { get; private set; }
        internal bool NeedParsePhones { get; private set; }

        private static readonly List<Type> StringTypes = new List<Type> {
            typeof(string), typeof(char)
        };
        private static readonly List<Type> DecimalTypes = new List<Type> {
            typeof(decimal), typeof(char), typeof(sbyte), typeof(byte), typeof(short), typeof(ushort),
            typeof(int), typeof(uint), typeof(long), typeof(ulong), typeof(float), typeof(double)
        };

        private bool freezed;

        private static readonly List<ISearchTokenProcessor> algorithmCompilers = new List<ISearchTokenProcessor> {
            //Процессор для строковых токенов
            new SearchTokenProcessor {
                SearchMethods = new Dictionary<SearcherPropertyMode, Func<object, SearcherToken, bool>> {
                    { SearcherPropertyMode.StringInclude, (o, sn) =>  SearchStringInclude(Convert.ToString(o), sn)},
                    { SearcherPropertyMode.Phones, (o, sn) =>  SearchPhoneNumberInclude(Convert.ToString(o), sn)},
                    { SearcherPropertyMode.StringStartsWith, (o, sn) => SearchStringStartsWith(Convert.ToString(o), sn) },
                    { SearcherPropertyMode.StringDigitsInclude, (o, sn) => SearchStringDigitsInclude(Convert.ToString(o), sn) },
                },
                PropFilter = (mode, type, propertyMode) => StringTypes.Contains(type),
                IsActiveOnToken = needle => !needle.IsDecimal,
                ConvertedTypes = StringTypes.Except(typeof(string).AsSequence()).ToList(),
            },
            //Процессор для числовых токенов
            new SearchTokenProcessor {
                SearchMethods = new Dictionary<SearcherPropertyMode, Func<object, SearcherToken, bool>> {
                    { SearcherPropertyMode.DecimalEquals, (o, n) => SearchDecimalEquals(Convert.ToDecimal(o), n) },
                    { SearcherPropertyMode.DecimalStartsWith, (o, n) => SearchDecimalStartsWith(Convert.ToDecimal(o), n) },
                    { SearcherPropertyMode.StringInclude, (d, n) => SearchStringInclude(Convert.ToString(d), n) },
                    { SearcherPropertyMode.Phones, (o, sn) =>  SearchPhoneNumberInclude(Convert.ToString(o), sn)},
                    { SearcherPropertyMode.StringStartsWith, (d, n) => SearchStringStartsWith(Convert.ToString(d), n) },
                    { SearcherPropertyMode.StringDigitsInclude, (d, n) =>SearchStringDigitsInclude(Convert.ToString(d), n)},
                },
                PropFilter = (mode, type, propertyMode) => DecimalTypes.Contains(type) ||
                    (!mode.Contains(SearcherMode.IgnoreStringPropertiesOnDecimalSearch) && StringTypes.Contains(type)),
                IsActiveOnToken = needle => needle.IsDecimal,
                ConvertedTypes = DecimalTypes.Except(typeof(decimal).AsSequence()).ToList(),
            },
            new SearchTokenProcessor
                {
                SearchMethods = new Dictionary<SearcherPropertyMode, Func<object, SearcherToken, bool>> {
                    { SearcherPropertyMode.Phones, (o, sn) =>  SearchPhoneNumberInclude(Convert.ToString(o), sn)},
                },
                PropFilter = (mode, type, propertyMode) => propertyMode == SearcherPropertyMode.Phones,
                IsActiveOnToken = needle => needle.IsPhone
                }
        };

        private SearcherMode mode;
        /// <summary>
        /// Параметры поиска.
        /// </summary>
        public SearcherMode Mode
        {
            get { return mode; }
            set
            {
                if (freezed)
                    throw new InvalidOperationException("Cannot change Mode. Algorithm is freezed.");

                mode = value;
            }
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
        public SearcherAlgorithm<TObj> AddProperty<TProp>(Func<TObj, TProp> propertyExpr, SearcherPropertyMode mode, params DependencyProperty[] depProp)
        {
            return AddProperty(propertyExpr, mode, null, depProp);
        }

        public SearcherAlgorithm<TObj> AddProperty<TProp>(Func<TObj, TProp> propertyExpr, SearcherPropertyMode mode, string format, params DependencyProperty[] depProp)
        {
            return AddProperty(propertyExpr, null, mode, format, depProp);
        }

        public SearcherAlgorithm<TObj> AddProperty<TProp>(Func<TObj, TProp> propertyExpr, string propertyKey, SearcherPropertyMode mode, string format, params DependencyProperty[] depProp)
        {
            properties.Add(new SearcherPropertyInfo<TObj>
                               {
                                   PropertyGetter = obj => propertyExpr(obj),
                                   SearchPropertyKey = propertyKey,
                                   Mode = mode,
                                   Format = format,
                                   Type = !mode.Contains(SearcherPropertyMode.List) ? typeof(TProp) : GetIEnumerableTypeArgument(typeof(TProp)),
                                   PropertyChains = new[] { depProp }
                               });
            return this;
        }

        public SearcherAlgorithm<TObj> AddProperty<TItem, TValue>(Func<TObj, IList<TItem>> propertyExpr, Func<TItem, TValue> listItemPropertyExpr, string propertyKey, SearcherPropertyMode mode, string format, params DependencyProperty[] depProp)
        {
            properties.Add(new SearcherPropertyInfo<TObj>
                               {
                                   PropertyGetter = obj => propertyExpr(obj),
                                   ListItemPropertyGetter = obj => listItemPropertyExpr((TItem)obj),
                                   SearchPropertyKey = propertyKey,
                                   Mode = mode | SearcherPropertyMode.List,
                                   Format = format,
                                   Type = typeof(TValue),
                                   PropertyChains = new[] { depProp }
                               });
            return this;
        }

        /// <summary>
        /// Скомпилировать алгоритм. Должен быть вызван после добавления критериев для
        /// свойств (<see cref="AddProperty{TProp}"/>) или изменения параметров поиска (<see cref="Mode"/>).
        /// </summary>
        /// <returns><c>this</c></returns>
        public SearcherAlgorithm<TObj> Freeze()
        {
            NeedParseDecimal = properties.Any(prop => prop.Mode.Contains(SearcherPropertyMode.DecimalModes));
            NeedParseDigits =
                properties.Any(
                    prop =>
                    prop.Mode.Contains(SearcherPropertyMode.StringDigitsInclude) ||
                    prop.Mode.Contains(SearcherPropertyMode.Phones));
            NeedParsePhones = properties.Any(prop => prop.Mode.Contains(SearcherPropertyMode.Phones));

            algorithmCompilers.ForEach(c => c.Freeze(this));

            freezed = true;
            return this;
        }

        public IEnumerable<DependencyProperty[]> GetPropertyChains()
        {
            return properties.Where(prop => prop.PropertyChains != null).SelectMany(prop => prop.PropertyChains);
        }

        internal bool Check(TObj obj, SearcherToken token)
        {
            CheckFreezed();

            return algorithmCompilers.Any(c => c.IsActiveOnToken(token) && c.Check(obj, token));
        }

        internal bool CheckWithMatch(TObj obj, SearcherToken token, SearcherMatchesContainer<TObj> matchesContainer)
        {
            CheckFreezed();

            var sum = 0;
            for (var i = 0; i < algorithmCompilers.Count; i++)
            {
                var algorithmCompiler = algorithmCompilers[i];
                if (algorithmCompiler.IsActiveOnToken(token))
                    sum += algorithmCompiler.Match(obj, matchesContainer, token);
            }

            return sum > 0;
        }

        private void CheckFreezed()
        {
            if (!freezed)
                throw new InvalidOperationException("Call Freeze method before using.");
        }

        #region Search methods
        private static bool SearchStringStartsWith(string searchingPropertyStringRep, SearcherToken token)
        {
            // <ap> WTF? Getting Thread.CurrentThread.CultureInfo takes 35% of time required for IndexOf
            return
                token.String.Length > 0 &&
                searchingPropertyStringRep != null &&
                Comparer.IsPrefix(searchingPropertyStringRep, token.String, CompareOptions.IgnoreCase);
        }

        private static bool SearchPhoneNumberInclude(string searchingPropertyStringRep, SearcherToken token)
        {
            if (searchingPropertyStringRep == null || token.String.Length == 0)
            {
                return false;
            }
            string phone = PhoneUtils.TryNormalize(searchingPropertyStringRep, CultureInfo.CurrentUICulture.Name);

            //Поддерживаем сценарий ввода части телефона. Например оператор ищет без кода страны и кода города (1112233)
            //в этом случае нормализатор подставит +
            return (phone != null && token.NormalizedPhone != null &&
                    Comparer.IndexOf(phone, token.NormalizedPhone, CompareOptions.Ordinal) != -1)
                   ||
                   Comparer.IndexOf(searchingPropertyStringRep, token.StringOnlyDigits, CompareOptions.IgnoreCase) != -1;
        }

        private static bool SearchStringInclude(string searchingPropertyStringRep, SearcherToken token)
        {
            return
                searchingPropertyStringRep != null && token.String.Length > 0 &&
                Comparer.IndexOf(searchingPropertyStringRep, token.String, CompareOptions.IgnoreCase) != -1;
        }

        // TODO <ap> parse searchingPropertyStringRep only once depending on token (create preparsed new{propparsed=prop} object and pass its props?)
        private static bool SearchStringDigitsInclude(string searchingPropertyStringRep, SearcherToken token)
        {
            var digits = token.StringOnlyDigits;
            if (searchingPropertyStringRep == null || digits.Length == 0)
                return false;

            var firstDigit = digits[0];
            if (digits.Length == 1)
            {
                for (var i = 0; i < searchingPropertyStringRep.Length; i++)
                {
                    if (searchingPropertyStringRep[i] == firstDigit)
                        return true;
                }
                return false;
            }

            var maxStartIndex = searchingPropertyStringRep.Length - digits.Length;
            for (var startIndex = 0; startIndex <= maxStartIndex; startIndex++)
            {
                if (searchingPropertyStringRep[startIndex] != firstDigit)
                    continue;
                for (int i = startIndex + 1, j = 1; i < searchingPropertyStringRep.Length; i++)
                {
                    var c = searchingPropertyStringRep[i];
                    if (!char.IsDigit(c))
                        continue;
                    if (c != digits[j])
                        break;
                    if (++j == digits.Length)
                        return true;
                }
            }
            return false;
        }

        private static bool SearchDecimalEquals(decimal searchingPropertyDecimalRep, SearcherToken token)
        {
            return searchingPropertyDecimalRep == token.Decimal;
        }

        // TODO <ap> parse searchingPropertyStringRep only once depending on token
        private static bool SearchDecimalStartsWith(decimal searchingPropertyDecimalRep, SearcherToken token)
        {
            return token.DecimalAbsLower == token.DecimalAbsUpper
                ? searchingPropertyDecimalRep == token.Decimal
                : (Math.Sign(searchingPropertyDecimalRep) == Math.Sign(token.Decimal) || Math.Sign(searchingPropertyDecimalRep) == 0 || Math.Sign(token.Decimal) == 0) &&
                    token.DecimalAbsLower <= Math.Abs(searchingPropertyDecimalRep) && Math.Abs(searchingPropertyDecimalRep) < token.DecimalAbsUpper;
        }
        #endregion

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
