using System;
using System.Linq;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public static class CollectionExtensions
    {
        /// <summary>
        /// Сортирует коллекцию объектов по значению некоторого булевого свойства (или выражения, полученного на основе объекта) 
        /// по возрастанию - сначала <c>false</c>, затем <c>true</c>.
        /// </summary>
        /// <typeparam name="T">Тип сравниваемых объектов.</typeparam>
        /// <param name="source">Список сортируемых объектов.</param>
        /// <param name="boolPropertySelector">Делегат для получения значения свойства (или выражения) объекта, по которому производится сравнение.</param>
        /// <remarks>
        /// Работа метода напоминает <see cref="System.Linq.Enumerable.OrderBy"/> за исключением того, что сортируется только по булевому выражению, за время O(n).
        /// Наиболее оптимально передавать такой <paramref name="boolPropertySelector"/>, который чаще будет равен <c>false</c> на входном списке объектов.
        /// </remarks>
        public static IEnumerable<T> BinaryOrderBy<T>([NotNull] this ICollection<T> source, [NotNull] Func<T, bool> boolPropertySelector)
        {
            if (source == null)
                throw new ArgumentNullException("source");
            if (boolPropertySelector == null)
                throw new ArgumentNullException("boolPropertySelector");

            var trueCount = source.Count(boolPropertySelector);
            var itemsWithTrue = new List<T>(trueCount);
            foreach (var item in source)
            {
                if (!boolPropertySelector(item))
                    yield return item;
                else
                    itemsWithTrue.Add(item);
            }
            foreach (var item in itemsWithTrue)
            {
                yield return item;
            }
        }
 
    }
}
