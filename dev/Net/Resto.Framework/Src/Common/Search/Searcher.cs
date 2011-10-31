using System;
using System.Collections.Generic;
using System.Linq;

namespace Resto.Framework.Common.Search
{
    /// <summary>
    /// Класс для проверки соответствия объекта типа <typeparamref name="TObj"/> поисковой строке по
    /// алгоритму <see cref="SearcherAlgorithm{TObj}"/>.
    /// </summary>
    /// <typeparam name="TObj">Класс объектов, по которым производится поиск.</typeparam>
    public class Searcher<TObj>
    {
        /// <summary>
        /// Максимальное количество результатов в последовательности. По умолчанию количество не ограничено (равно <see cref="int.MaxValue"/>).
        /// </summary>
        public int MaxMatches { get; set; }

        private List<SearcherToken> Needles = new List<SearcherToken>();

        public Searcher()
        {
            MaxMatches = int.MaxValue;
        }

        /// <summary>
        /// Подготовить поисковую строку для поиска.
        /// Последующие вызовы методов поиска, не принимающих аргумент <paramref name="searchString"/>, не потребуют анализа поисковой строки.
        /// Используйте, если методы будут вызываться несколько раз.
        /// </summary>
        /// <param name="alg">Алгоритм, по котрому проверяется соответствие.</param>
        /// <param name="searchString">Поисковая строка.</param>
        public void Prepare(SearcherAlgorithm<TObj> alg, string searchString)
        {
            Needles = SplitSearchStringToNeedles(searchString, alg);
        }

        /// <summary>
        /// Проверить соответствие объекта <paramref name="obj"/> поисковой строке <paramref name="searchString"/> по алгоритму <paramref name="alg"/>.
        /// Последующие вызовы методов поиска, не принимающих аргумент <paramref name="searchString"/>, будут производить поиск по последней переданной строке.
        /// </summary>
        /// <param name="obj">Проверяемый объект.</param>
        /// <param name="alg">Алгоритм, по которому проверяется соответствие.</param>
        /// <param name="searchString">Поисковая строка.</param>
        /// <returns><c>true</c>, если объект соответствует поисковой строке; <c>false</c> в противном случае.</returns>
        public bool Check(TObj obj, SearcherAlgorithm<TObj> alg, string searchString)
        {
            Prepare(alg, searchString);
            return Check(obj, alg);
        }

        /// <summary>
        /// Проверить соответствие объекта <paramref name="obj"/> по алгоритму <paramref name="alg"/> поисковой строке,
        /// которая была передана в один из методов, принимающих аргумент <c>searchString</c>.
        /// </summary>
        /// <param name="obj">Проверяемый объект.</param>
        /// <param name="alg">Алгоритм, по которому проверяется соответствие.</param>
        /// <returns><c>true</c>, если объект соответствует поисковой строке; <c>false</c> в противном случае.</returns>
        public bool Check(TObj obj, SearcherAlgorithm<TObj> alg)
        {
            return Needles.Any() ? Needles.All(needle => alg.Check(obj, needle)) : false;
        }

        /// <summary>
        /// Проверить соответствие объекта <paramref name="obj"/> поисковой строке <paramref name="searchString"/> по алгоритму <paramref name="alg"/>
        /// и вернуть результат со списком найденных значений.
        /// Последующие вызовы методов поиска, не принимающих аргумент <paramref name="searchString"/>, будут производить поиск по последней переданной строке.
        /// </summary>
        /// <param name="obj">Проверяемый объект.</param>
        /// <param name="alg">Алгоритм, по которому проверяется соответствие.</param>
        /// <param name="searchString">Поисковая строка.</param>
        /// <returns>Результат <see cref="SearcherMatchesContaineresContainer{TObj}"/> со списком найденных значений.</returns>
        public SearcherMatchesContainer<TObj> CheckMatch(TObj obj, SearcherAlgorithm<TObj> alg, string searchString)
        {
            Prepare(alg, searchString);
            return CheckMatch(obj, alg);
        }

        /// <summary>
        /// Проверить соответствие объекта <paramref name="obj"/> по алгоритму <paramref name="alg"/> поисковой строке,
        /// которая была передана в один из методов, принимающих аргумент <c>searchString</c>,
        /// и вернуть результат со списком найденных значений.
        /// </summary>
        /// <param name="obj">Проверяемый объект.</param>
        /// <param name="alg">Алгоритм, по которому проверяется соответствие.</param>
        /// <returns>Объект <see cref="SearcherMatchesContaineresContainer{TObj}"/> со списком найденных значений.</returns>
        public SearcherMatchesContainer<TObj> CheckMatch(TObj obj, SearcherAlgorithm<TObj> alg)
        {
            var match = new SearcherMatchesContainer<TObj>(obj);
            if (!Needles.All(needle => alg.CheckWithMatch(obj, needle, match)))
                match.Clear();
            match.Unique();
            return match;
        }

        /// <summary>
        /// Выбрать в последовательности <paramref name="source"/> объекты, соответствующие поисковой строке <paramref name="searchString"/> по алгоритму <paramref name="alg"/>.
        /// Последующие вызовы методов поиска, не принимающих аргумент <paramref name="searchString"/>, будут производить поиск по последней переданной строке.
        /// </summary>
        /// <param name="source">Последовательность, в которой производится поиск.</param>
        /// <param name="alg">Алгоритм, по которому проверяется соответствие.</param>
        /// <param name="searchString">Поисковая строка.</param>
        /// <returns>Отфильтрованная последовательность.</returns>
        public IEnumerable<TObj> Filter(IEnumerable<TObj> source, SearcherAlgorithm<TObj> alg, string searchString)
        {
            Prepare(alg, searchString);
            return Filter(source, alg);
        }

        /// <summary>
        /// Выбрать в последовательности <paramref name="source"/> объекты по алгоритму <paramref name="alg"/>, соответствующие поисковой строке,
        /// которая была передана в один из методов, принимающих аргумент <c>searchString</c>.
        /// </summary>
        /// <param name="source">Последовательность, в которой производится поиск.</param>
        /// <param name="alg">Алгоритм, по которому проверяется соответствие.</param>
        /// <returns>Отфильтрованная последовательность.</returns>
        public IEnumerable<TObj> Filter(IEnumerable<TObj> source, SearcherAlgorithm<TObj> alg)
        {
            return Needles.Any() ? source.Where(obj => Needles.All(needle => alg.Check(obj, needle))).Take(MaxMatches) : Enumerable.Empty<TObj>();
        }

        /// <summary>
        /// Выбрать в последовательности <paramref name="source"/> объекты, соответствующие поисковой строке <paramref name="searchString"/> по алгоритму <paramref name="alg"/>,
        /// и вернуть список результатов со списками найденных значений.
        /// Последующие вызовы методов поиска, не принимающих аргумент <paramref name="searchString"/>, будут производить поиск по последней переданной строке.
        /// </summary>
        /// <param name="source">Последовательность, в которой производится поиск.</param>
        /// <param name="alg">Алгоритм, по которому проверяется соответствие.</param>
        /// <param name="searchString">Поисковая строка.</param>
        /// <returns>Список результатов <see cref="SearcherMatchesContaineresContainer{TObj}"/> со списками найденных значений.</returns>
        public IEnumerable<SearcherMatchesContainer<TObj>> FilterMatch(IEnumerable<TObj> source, SearcherAlgorithm<TObj> alg, string searchString)
        {
            Prepare(alg, searchString);
            return FilterMatch(source, alg);
        }

        /// <summary>
        /// Выбрать в последовательности <paramref name="source"/> объекты по алгоритму <paramref name="alg"/>, соответствующие поисковой строке,
        /// которая была передана в один из методов, принимающих аргумент <c>searchString</c>,
        /// и вернуть список результатов со списками найденных значений.
        /// </summary>
        /// <param name="source">Последовательность, в которой производится поиск.</param>
        /// <param name="alg">Алгоритм, по которому проверяется соответствие.</param>
        /// <returns>Список результатов <see cref="SearcherMatchesContaineresContainer{TObj}"/> со списками найденных значений.</returns>
        public IEnumerable<SearcherMatchesContainer<TObj>> FilterMatch(IEnumerable<TObj> source, SearcherAlgorithm<TObj> alg)
        {
            return source.Select(obj => CheckMatch(obj, alg)).Where(match => match.IsMatched).Take(MaxMatches);
        }

        private static List<SearcherToken> SplitSearchStringToNeedles(string searchString, SearcherAlgorithm<TObj> alg)
        {
            return
                (!string.IsNullOrEmpty(searchString)
                    ? searchString.Split(new[] { ' ', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    : new string[0])
                .Select(search => new SearcherToken(search, alg.NeedParseDecimal, alg.NeedParseDigits))
                .ToList();
        }
    }
}
