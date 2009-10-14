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
        private List<SearcherNeedle<TObj>> Needles = new List<SearcherNeedle<TObj>>();

        /// <summary>
        /// Подготовить поисковую строку для поиска. Последующие вызовы <see cref="Check(TObj,Resto.Framework.Common.Search.SearcherAlgorithm{TObj})"/>
        /// и <see cref="Filter(IEnumerable{TObj},SearcherAlgorithm{TObj})"/>
        /// не потребуют анализа поисковой строки. Используйте, если методы будут вызываться несколько раз.
        /// </summary>
        /// <param name="alg">Алгоритм, по котрому проверяется соответствие.</param>
        /// <param name="searchString">Поисковая строка.</param>
        public void Prepare(SearcherAlgorithm<TObj> alg, string searchString)
        {
            Needles = SplitSearchStringToNeedles(searchString, alg);
        }

        /// <summary>
        /// Проверить соответствие объекта <paramref name="obj"/> поисковой строке <paramref name="searchString"/>
        /// по алгоритму <paramref name="alg"/>. Последующие вызовы <see cref="Check(TObj,Resto.Framework.Common.Search.SearcherAlgorithm{TObj})"/>
        /// и <see cref="Filter(IEnumerable{TObj},SearcherAlgorithm{TObj})"/>
        /// (без передачи новой поисковой строки) будут производить поиск по последней переданной строке.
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
        /// Проверить соответствие объекта <paramref name="obj"/> по алгоритму <paramref name="alg"/>
        /// поисковой строке, которая была передана в один из методов:
        /// <list type="bullet"><item><description><see cref="Prepare"/></description></item></list>
        /// <list type="bullet"><item><description><see cref="Check(TObj,SearcherAlgorithm{TObj},string)"/></description></item></list>
        /// <list type="bullet"><item><description><see cref="Filter(IEnumerable{TObj},SearcherAlgorithm{TObj},string)"/></description></item></list>
        /// </summary>
        /// <param name="obj">Проверяемый объект.</param>
        /// <param name="alg">Алгоритм, по которому проверяется соответствие.</param>
        /// <returns><c>true</c>, если объект соответствует поисковой строке; <c>false</c> в противном случае.</returns>
        public bool Check(TObj obj, SearcherAlgorithm<TObj> alg)
        {
            return Needles.Any() ? Needles.All(needle => alg.Check(obj, needle)) : false;
        }

        public SearcherMatch<TObj> CheckMatch(TObj obj, SearcherAlgorithm<TObj> alg, string searchString)
        {
            Prepare(alg, searchString);
            return CheckMatch(obj, alg);
        }

        public SearcherMatch<TObj> CheckMatch(TObj obj, SearcherAlgorithm<TObj> alg)
        {
            var match = new SearcherMatch<TObj>(obj);
            if (!Needles.All(needle => alg.CheckWithMatch(obj, needle, match)))
                match.Clear();
            match.Unique();
            return match;
        }

        /// <summary>
        /// Выбрать в последовательности <paramref name="source"/> объекты, соответствующие поисковой строке <paramref name="searchString"/>
        /// по алгоритму <paramref name="alg"/>. Последующие вызовы <see cref="Check(TObj,SearcherAlgorithm{TObj})"/>
        /// и <see cref="Filter(IEnumerable{TObj},SearcherAlgorithm{TObj})"/>
        /// (без передачи новой поисковой строки) будут производить поиск по последней переданной строке.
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
        /// Выбрать в последовательности <paramref name="source"/> объекты по алгоритму <paramref name="alg"/>, соответствующие
        /// поисковой строке, которая была передана в один из методов:
        /// <list type="bullet"><item><description><see cref="Prepare"/></description></item></list>
        /// <list type="bullet"><item><description><see cref="Check(TObj,SearcherAlgorithm{TObj},string)"/></description></item></list>
        /// <list type="bullet"><item><description><see cref="Filter(IEnumerable{TObj},SearcherAlgorithm{TObj},string)"/></description></item></list>
        /// </summary>
        /// <param name="source">Последовательность, в которой производится поиск.</param>
        /// <param name="alg">Алгоритм, по которому проверяется соответствие.</param>
        /// <returns>Отфильтрованная последовательность.</returns>
        public IEnumerable<TObj> Filter(IEnumerable<TObj> source, SearcherAlgorithm<TObj> alg)
        {
            return Needles.Any() ? source.Where(obj => Needles.All(needle => alg.Check(obj, needle))) : Enumerable.Empty<TObj>();
        }

        public IEnumerable<SearcherMatch<TObj>> FilterMatch(IEnumerable<TObj> source, SearcherAlgorithm<TObj> alg, string searchString)
        {
            Prepare(alg, searchString);
            return FilterMatch(source, alg);
        }

        public IEnumerable<SearcherMatch<TObj>> FilterMatch(IEnumerable<TObj> source, SearcherAlgorithm<TObj> alg)
        {
            return source.Select(obj => CheckMatch(obj, alg)).Where(match => match.IsMatched);
        }

        private static List<SearcherNeedle<TObj>> SplitSearchStringToNeedles(string searchString, SearcherAlgorithm<TObj> alg)
        {
            return
                (!string.IsNullOrEmpty(searchString)
                    ? searchString.Split(new[] { ' ', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    : new string[0])
                .Select(search => new SearcherNeedle<TObj>(alg, search))
                .ToList();
        }
    }
}
