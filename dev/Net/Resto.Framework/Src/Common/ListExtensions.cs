using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Класс-расширитель для <see cref="IList{T}"/> и <see cref="List{T}"/>.
    /// </summary>
    public static class ListExtensions
    {
        public static bool CheckIndex<TSource>([NotNull]this IList<TSource> source, int index)
        {
            return index >= 0 && source.Count > index;
        }

        public static IEnumerable<TSource> TakeFrom<TSource>([NotNull]this IList<TSource> source, int index)
        {
            if (index < 0 || index >= source.Count)
                throw new ArgumentOutOfRangeException("index");
            for (int i = index; i < source.Count; i++)
                yield return source[i];
        }

        public static IEnumerable<TSource> TakeFromReverse<TSource>([NotNull]this IList<TSource> source, int index)
        {
            if (index < 0 || index >= source.Count)
                throw new ArgumentOutOfRangeException("index");
            for (int i = index; i >= 0; i--)
                yield return source[i];
        }

        /// <summary>
        /// Сортирует список объектов по значению некоторого свойства (или выражения, полученного на основе объекта).
        /// </summary>
        /// <typeparam name="T">Тип сравниваемых объектов.</typeparam>
        /// <typeparam name="U">Тип свойства (или выражения), по которому сравниваются объекты списка.</typeparam>
        /// <param name="list">Список сортируемых объектов.</param>
        /// <param name="propertySelector">Делегат для получения значения свойства (или выражения) объекта, по которому производится сравнение.</param>
        /// <remarks>
        /// Работа метода напоминает <see cref="System.Linq.Enumerable.OrderBy"/> за исключением того, что сортируется непосредственно сам список.
        /// Это удобно при использовании <c>readonly</c> списков.
        /// Для сортировки значений используется <see cref="PropertyComparer{T, U}"/>.
        /// </remarks>
        public static void Sort<T, U>([NotNull]this List<T> list, [NotNull]Func<T, U> propertySelector)
            where T : class
            where U : IComparable<U>
        {
            list.Sort(new PropertyComparer<T, U>(propertySelector));
        }

        /// <summary>
        /// Сортирует список объектов по значению некоторого строкового свойства (или выражения, полученного на основе объекта).
        /// </summary>
        /// <typeparam name="T">Тип сравниваемых объектов.</typeparam>
        /// <param name="list">Список сортируемых объектов.</param>
        /// <param name="propertySelector">Делегат для получения значения свойства (или выражения) объекта, по которому производится сравнение.</param>
        /// <remarks>
        /// Работа метода напоминает <see cref="System.Linq.Enumerable.OrderBy"/> за исключением того, что сортируется непосредственно сам список.
        /// Это удобно при использовании <c>readonly</c> списков.
        /// Для сортировки значений используется <see cref="StringPropertyComparer{T}"/>.
        /// </remarks>
        public static void Sort<T>([NotNull]this List<T> list, [NotNull]Func<T, string> propertySelector)
            where T : class
        {
            list.Sort(new StringPropertyComparer<T>(propertySelector));
        }

        public static void RemoveAll<T>(this ICollection<T> list, IList<T> itemsToRemove)
        {
            foreach (var item in itemsToRemove)
                list.Remove(item);
        }

        public static void RemoveAll<T>([NotNull] this IList<T> list, [NotNull, InstantHandle] Func<T, bool> filter)
        {
            var index1 = 0;

            while (index1 < list.Count && !filter(list[index1]))
                ++index1;

            if (index1 >= list.Count)
                return;

            var index2 = index1 + 1;

            while (index2 < list.Count)
            {
                while (index2 < list.Count && filter(list[index2]))
                    ++index2;

                if (index2 < list.Count)
                    list[index1++] = list[index2++];
            }

            //Инвариант: index2 = list.Count

            while (--index2 >= index1)
                list.RemoveAt(index2);
        }

        /// <summary>
        /// Альтернативная реализация специально для BindingList-а, чтобы формировались правильные event-ы модификации
        /// </summary>
        public static void RemoveAll<T>(this BindingList<T> list, Func<T, bool> filter)
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (filter(list[i]))
                {
                    list.RemoveAt(i);
                }
            }
        }

        public static ReadOnlyCollection<T> AsReadOnly<T>([NotNull] this IList<T> list)
        {
            if (list == null)
                throw new ArgumentNullException("list");

            return new ReadOnlyCollection<T>(list);
        }

        /// <summary>
        /// Делит элементы исходного списка на указанное количество примерно равных по размеру групп (последняя группа может оказаться больше остальных).
        /// </summary>
        /// <param name="items">Исходный список</param>
        /// <param name="chunksCount">Требуемое количество групп.</param>
        [NotNull]
        public static IEnumerable<List<T>> Split<T>([NotNull] this List<T> items, int chunksCount)
        {
            if (items == null)
                throw new ArgumentNullException("items");
            if (chunksCount <= 0)
                throw new ArgumentOutOfRangeException("chunksCount", chunksCount, "Chunks count must be greater than zero.");
            if (chunksCount > items.Count)
                throw new ArgumentOutOfRangeException("chunksCount", chunksCount, "Chunks count must be less or equal to items count.");

            var chunkSize = items.Count / chunksCount;
            return Enumerable.Range(0, chunksCount)
                .Select(i => items.GetRange(i * chunkSize, i < chunksCount - 1 ? chunkSize : items.Count - i * chunkSize));
        }
    }
}