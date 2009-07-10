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
        /// Проверить соответствие объекта <paramref name="obj"/> поисковой строке <paramref name="searchString"/>
        /// по алгоритму <paramref name="alg"/>.
        /// </summary>
        /// <param name="obj">Проверяемый объект.</param>
        /// <param name="alg">Алгоритм, по которому проверяется соответствие.</param>
        /// <param name="searchString">Поисковая строка.</param>
        /// <returns><c>true</c>, если объект соответствует поисковой строке; <c>false</c> в противном случае.</returns>
        public bool Match(TObj obj, SearcherAlgorithm<TObj> alg, string searchString)
        {
            var needles = SplitSearchStringToNeedles(searchString, alg);
            return needles.Any() ? needles.All(needle => alg.Match(obj, needle)) : false;
        }

        /// <summary>
        /// Выбрать в последовательности <paramref name="source"/> объекты, соответствующие поисковой строке <paramref name="searchString"/>
        /// по алгоритму <paramref name="alg"/>.
        /// </summary>
        /// <param name="source">Последовательность, в которой производится поиск.</param>
        /// <param name="alg">Алгоритм, по которому проверяется соответствие.</param>
        /// <param name="searchString">Поисковая строка.</param>
        /// <returns>Отфильтрованная последовательность.</returns>
        public IEnumerable<TObj> Filter(IEnumerable<TObj> source, SearcherAlgorithm<TObj> alg, string searchString)
        {
            var needles = SplitSearchStringToNeedles(searchString, alg);
            return needles.Any() ? source.Where(obj => needles.All(needle => alg.Match(obj, needle))) : Enumerable.Empty<TObj>();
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
