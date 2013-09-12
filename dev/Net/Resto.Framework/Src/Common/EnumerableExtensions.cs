using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Методы для работы с <see cref="IEnumerable{T}"/>.
    /// </summary>
    public static class EnumerableExtensions
    {
        /// <summary>
        /// Индекс ненайденного значения.
        /// </summary>
        public const int NotFound = -1;

        /// <summary>
        /// Возвращает последовательность, образованную добавлением <paramref name="item"/> в
        /// конец последовательности <paramref name="sequence"/>.
        /// </summary>
        /// <typeparam name="TSource">Тип элементов в последовательности <paramref name="sequence"/>.</typeparam>
        /// <param name="sequence">Последовательность, в конец которой добавляется элемент <paramref name="item"/>.</param>
        /// <param name="item">Добавляемый элемент.</param>
        /// <returns>
        /// Последовательность, образованная добавлением <paramref name="item"/> в
        /// конец последовательности <paramref name="sequence"/>.
        /// </returns>
        /// 
        /// <exception cref="ArgumentNullException">
        /// <paramref name="sequence"/><c> == null</c>.
        /// </exception>
        public static IEnumerable<TSource> ContinueWith<TSource>([NotNull] this IEnumerable<TSource> sequence, TSource item)
        {
            if (sequence == null)
                throw new ArgumentNullException("sequence");

            return sequence.Concat(item.AsSequence());
        }

        /// <summary>
        /// Возвращает последовательность, образованную добавлением <paramref name="items"/> в
        /// конец последовательности <paramref name="sequence"/>.
        /// </summary>
        /// <typeparam name="TSource">Тип элементов в последовательности <paramref name="sequence"/>.</typeparam>
        /// <param name="sequence">Последовательность, в конец которой добавляется элементы <paramref name="items"/>.</param>
        /// <param name="items">Добавляемые элементы.</param>
        /// <returns>
        /// Последовательность, образованная добавлением <paramref name="items"/> в
        /// конец последовательности <paramref name="sequence"/>.
        /// </returns>
        /// 
        /// <exception cref="ArgumentNullException">
        /// <paramref name="sequence"/><c> == null</c> или <paramref name="items"/><c> == null</c>.
        /// </exception>
        public static IEnumerable<TSource> ContinueWith<TSource>([NotNull] this IEnumerable<TSource> sequence, params TSource[] items)
        {
            if (sequence == null)
                throw new ArgumentNullException("sequence");
            if (items == null)
                throw new ArgumentNullException("items");

            return sequence.Concat(items);
        }

        /// <summary>
        /// Возвращает последовательность, образованную вставкой <paramref name="item"/> в
        /// последовательность <paramref name="sequence"/> в позицию с индексом <paramref name="index"/>.
        /// Если количество элементов в последовательности <paramref name="sequence"/> больше или равно
        /// значению <paramref name="index"/>, <paramref name="item"/> добавляется в конец последовательности.
        /// </summary>
        /// <typeparam name="TSource">Тип элементов в последовательности <paramref name="sequence"/>.</typeparam>
        /// <param name="sequence">Последовательность, в которую вставляется элемент <paramref name="item"/>.</param>
        /// <param name="index">
        /// Отсчитываемый от нуля индекс позиции в последовательности <paramref name="sequence"/>
        /// в которую будет вставлен элемент <paramref name="item"/>.
        /// </param>
        /// <param name="item">Вставляемый элемент.</param>
        /// <returns>
        /// Последовательность, образованная вставкой <paramref name="item"/> в
        /// последовательность <paramref name="sequence"/> в позицию с индексом <paramref name="index"/>.
        /// </returns>
        /// 
        /// <exception cref="ArgumentNullException">
        /// <paramref name="sequence"/><c> == null</c>.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="index"/><c> &lt; 0</c>.
        /// </exception>
        public static IEnumerable<TSource> SequenceInsert<TSource>([NotNull] this IEnumerable<TSource> sequence, int index,
                                                           TSource item)
        {
            if (sequence == null)
                throw new ArgumentNullException("sequence");
            if (index < 0)
                throw new ArgumentOutOfRangeException("index", index, "Index cannot be less than zero.");

            int counter = 0;
            bool inserted = false;
            foreach (var t in sequence)
            {
                if (!inserted)
                {
                    if (counter == index)
                    {
                        inserted = true;
                        yield return item;
                    }
                    else
                    {
                        counter++;
                    }
                }
                yield return t;
            }
            if (!inserted)
                yield return item;
        }

        /// <summary>
        /// Преобразует элемент <paramref name="item"/> в последовательность, состоящую из одного элемента.
        /// </summary>
        /// <typeparam name="TSource">Тип элемента <paramref name="item"/> и тип элементов возвращаемой последовательности.</typeparam>
        /// <param name="item">Элемент, преобразуемый в последовательность.</param>
        /// <returns>Последовательность, состоящая из одного элемента, <paramref name="item"/>.</returns>
        public static IEnumerable<TSource> AsSequence<TSource>(this TSource item)
        {
            return EnumerableEx.Return(item);
        }

        /// <summary>
        /// Проверяет, что последовательность <paramref name="sequence"/> содержит
        /// не менее чем <paramref name="count"/> элементов.
        /// </summary>
        /// <typeparam name="TSource">Тип элементов в последовательности <paramref name="sequence"/>.</typeparam>
        /// <param name="sequence">Проверяемая последовательность</param>
        /// <param name="count">Минимально допустимое количество элементов.</param>
        /// <returns>
        /// <c>true</c>, если количество элементов в последовательности <paramref name="sequence"/> больше или равно <paramref name="count"/>,
        /// <c>false</c> в противном случае.
        /// </returns>
        /// 
        /// <exception cref="ArgumentNullException">
        /// <paramref name="sequence"/><c> == null</c>.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="count"/><c> &lt; 0.</c>
        /// </exception>
        public static bool AtLeast<TSource>([NotNull] this IEnumerable<TSource> sequence, int count)
        {
            if (sequence == null)
                throw new ArgumentNullException("sequence");
            if (count < 0)
                throw new ArgumentOutOfRangeException("count", count, "Count cannot be less than zero.");

            int counter = 0;
            using (var enumerable = sequence.GetEnumerator())
            {
                while (enumerable.MoveNext())
                {
                    if (++counter >= count)
                        return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Проверяет, что последовательность <paramref name="sequence"/> содержит
        /// не менее чем <paramref name="count"/> элементов, удовлетворяющих предикату <paramref name="predicate"/>.
        /// </summary>
        /// <typeparam name="TSource">Тип элементов в последовательности <paramref name="sequence"/>.</typeparam>
        /// <param name="sequence">Проверяемая последовательность</param>
        /// <param name="count">Минимально допустимое количество элементов.</param>
        /// <param name="predicate">Предикат, определяющий учитываемые элементы.</param>
        /// <returns>
        /// <c>true</c>, если количество элементов в последовательности <paramref name="sequence"/>, удовлетворяющих предикату,
        /// больше или равно <paramref name="count"/>,
        /// <c>false</c> в противном случае.
        /// </returns>
        /// 
        /// <exception cref="ArgumentNullException">
        /// <paramref name="sequence"/><c> == null</c>.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="count"/><c> &lt; 0.</c>
        /// </exception>
        public static bool AtLeast<TSource>([NotNull] this IEnumerable<TSource> sequence, int count,
                                            [NotNull] Func<TSource, bool> predicate)
        {
            if (sequence == null)
                throw new ArgumentNullException("sequence");
            if (predicate == null)
                throw new ArgumentNullException("predicate");
            if (count < 0)
                throw new ArgumentOutOfRangeException("count", count, "Count cannot be less than zero.");

            return sequence.Where(predicate).AtLeast(count);
        }

        /// <summary>
        /// Проверяет, что последовательность <paramref name="sequence"/> содержит
        /// не более чем <paramref name="count"/> элементов.
        /// </summary>
        /// <typeparam name="TSource">Тип элементов в последовательности <paramref name="sequence"/>.</typeparam>
        /// <param name="sequence">Проверяемая последовательность</param>
        /// <param name="count">Максимально допустимое количество элементов.</param>
        /// <returns>
        /// <c>true</c>, если количество элементов в последовательности <paramref name="sequence"/> меньше или равно <paramref name="count"/>,
        /// <c>false</c> в противном случае.
        /// </returns>
        /// 
        /// <exception cref="ArgumentNullException">
        /// <paramref name="sequence"/><c> == null</c>.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="count"/><c> &lt; 0.</c>
        /// </exception>
        public static bool AtMost<TSource>([NotNull] this IEnumerable<TSource> sequence, int count)
        {
            if (sequence == null)
                throw new ArgumentNullException("sequence");
            if (count < 0)
                throw new ArgumentOutOfRangeException("count", count, "Count cannot be less than zero.");

            int counter = 0;
            using (var enumerable = sequence.GetEnumerator())
            {
                while (enumerable.MoveNext())
                {
                    if (++counter > count)
                        return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Проверяет, что последовательность <paramref name="sequence"/> содержит
        /// не более чем <paramref name="count"/> элементов, удовлетворяющих предикату <paramref name="predicate"/>.
        /// </summary>
        /// <typeparam name="TSource">Тип элементов в последовательности <paramref name="sequence"/>.</typeparam>
        /// <param name="sequence">Проверяемая последовательность</param>
        /// <param name="count">Максимально допустимое количество элементов.</param>
        /// <param name="predicate">Предикат, определяющий учитываемые элементы.</param>
        /// <returns>
        /// <c>true</c>, если количество элементов в последовательности <paramref name="sequence"/>, удовлетворяющих предикату,
        /// меньше или равно <paramref name="count"/>,
        /// <c>false</c> в противном случае.
        /// </returns>
        /// 
        /// <exception cref="ArgumentNullException">
        /// <paramref name="sequence"/><c> == null</c>.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="count"/><c> &lt; 0.</c>
        /// </exception>
        public static bool AtMost<TSource>([NotNull] this IEnumerable<TSource> sequence, int count,
                                           [NotNull] Func<TSource, bool> predicate)
        {
            if (sequence == null)
                throw new ArgumentNullException("sequence");
            if (predicate == null)
                throw new ArgumentNullException("predicate");
            if (count < 0)
                throw new ArgumentOutOfRangeException("count", count, "Count cannot be less than zero.");

            return sequence.Where(predicate).AtMost(count);
        }

        /// <summary>
        /// Ищет первый дубликат в последовательности <paramref name="sequence"/>.
        /// </summary>
        /// <typeparam name="TSource">Тип элементов в последовательности <paramref name="sequence"/>.</typeparam>
        /// <param name="sequence">Последовательность, в которой ищется дубликат.</param>
        /// <returns>Первый найденный дубликат, или default(<typeparamref name="TSource"/>), если дубликатов нет.</returns>
        public static TSource FirstDuplicateOrDefault<TSource>([NotNull] this IEnumerable<TSource> sequence)
        {
            if (sequence == null)
                throw new ArgumentNullException("sequence");

            var hashSet = new HashSet<TSource>();
            return sequence.FirstOrDefault(e => !hashSet.Add(e));
        }

        /// <summary>
        /// Ищет дубликаты в последовательности <paramref name="sequence"/>.
        /// </summary>
        /// <typeparam name="TSource">Тип элементов в последовательности <paramref name="sequence"/>.</typeparam>
        /// <param name="sequence">Последовательность, в которой ищутся дубликаты.</param>
        /// <returns>true, если дубликаты есть, иначе false.</returns>
        public static bool HasDuplicates<TSource>([NotNull] this IEnumerable<TSource> sequence)
        {
            if (sequence == null)
                throw new ArgumentNullException("sequence");

            var hashSet = new HashSet<TSource>();
            return sequence.Any(e => !hashSet.Add(e));
        }

        /// <summary>
        /// Получает положение элемента <paramref name="element"/> в последовательности <paramref name="sequence"/>.
        /// Равенство проверяется методом TSource.Equals. Если элемент встречается несколько раз,
        /// возвращается положение первого из них.
        /// </summary>
        /// <typeparam name="TSource">Тип элементов в последовательности <paramref name="sequence"/>.</typeparam>
        /// <param name="sequence">Последовательность, по которой производится поиск.</param>
        /// <param name="element">Искомый элемент.</param>
        /// <returns>Положение элемента в последовательности, если он найден; <see cref="NotFound"/> (-1) в противном случае.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="sequence"/><c> == null</c>.
        /// </exception>
        public static int IndexOf<TSource>([NotNull] this IEnumerable<TSource> sequence, TSource element)
        {
            if (sequence == null)
                throw new ArgumentNullException("sequence");

            int index = 0;
            foreach (TSource item in sequence)
            {
                if (element.Equals(item))
                    return index;
                index++;
            }
            return NotFound;
        }

        /// <summary>
        /// Получает положение элемента в последовательности <paramref name="sequence"/>, удовлетворяющего предикату
        /// <paramref name="predicate"/>. Если предикату удовлетворяет несколько элементов, возвращается положение первого из них.
        /// </summary>
        /// <typeparam name="TSource">Тип элементов в последовательности <paramref name="sequence"/>.</typeparam>
        /// <param name="sequence">Последовательность, по которой производится поиск.</param>
        /// <param name="predicate">Предикат, определяющий искомый элемент.</param>
        /// <returns>Положение элемента в последовательности, если он найден; <see cref="NotFound"/> (-1) в противном случае.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="sequence"/><c> == null</c>.
        /// </exception>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="predicate"/><c> == null</c>.
        /// </exception>
        public static int IndexOf<TSource>([NotNull] this IEnumerable<TSource> sequence, [NotNull] Func<TSource, bool> predicate)
        {
            if (sequence == null)
                throw new ArgumentNullException("sequence");
            if (predicate == null)
                throw new ArgumentNullException("predicate");

            int index = 0;
            foreach (TSource item in sequence)
            {
                if (predicate(item))
                    return index;
                index++;
            }
            return NotFound;
        }

        /// <summary>
        /// Группирует исходную последовательность <paramref name="sequenceSelector"/> по ключу, возвращаемому <paramref name="keySelector"/>,
        /// и возвращает группы элементов, преобразованные <paramref name="sequenceSelector"/>.
        /// </summary>
        /// <typeparam name="TSource">Тип элементов исходной последовательности.</typeparam>
        /// <typeparam name="TKey">Тип ключа, по которому производится группировка.</typeparam>
        /// <typeparam name="TResult">Тип элементов в группах результирующей последовательности.</typeparam>
        /// <param name="source">Исходная последовательность.</param>
        /// <param name="keySelector">Ключ, по которому производится группировка.</param>
        /// <param name="sequenceSelector">Преобразование последовательности.</param>
        /// <returns>Последовательность групп.</returns>
        public static IEnumerable<IGrouping<TKey, TResult>> GroupBySelect<TSource, TKey, TResult>(
            [NotNull] this IEnumerable<TSource> source,
            [NotNull] Func<TSource, TKey> keySelector,
            [NotNull] Func<IEnumerable<TSource>, IEnumerable<TResult>> sequenceSelector)
        {
            return source
                .GroupBy(keySelector)
                .Select(group => new Grouping<TKey, TResult>(group.Key, sequenceSelector(group)).AsGrouping());
        }

        /// <summary>
        /// Вернуть значение из первого элемента последовательности <paramref name="source"/>, удовлетворяющего
        /// предикату <paramref name="predicate"/>, или <paramref name="defaultValue"/>, если ни один элемент предикату
        /// не удовлетворяет.
        /// </summary>
        /// <typeparam name="TSource">Тип элементов, по которым производится поиск.</typeparam>
        /// <typeparam name="TResult">Тип результата.</typeparam>
        /// <param name="source">Входная последовательность.</param>
        /// <param name="predicate">Предикат, проверяющий входную последовательность.</param>
        /// <param name="resultSelector">Функция для извлечения результата из найденного элемента.</param>
        /// <param name="defaultValue">Значение, возвращаемое, если элемент не найден.</param>
        /// <returns>
        /// Результат, возвращённый <paramref name="resultSelector"/>, если элемент найден.
        /// В противном случае <paramref name="defaultValue"/>.
        /// </returns>
        public static TResult FirstOrDefault<TSource, TResult>(
            [NotNull] this IEnumerable<TSource> source,
            [NotNull] Func<TSource, bool> predicate,
            [NotNull] Func<TSource, TResult> resultSelector,
            TResult defaultValue)
        {
            foreach (TSource item in source)
                if (predicate(item))
                    return resultSelector(item);
            return defaultValue;
        }

        /// <summary>
        /// Вернуть значение из первого элемента последовательности <paramref name="source"/>, удовлетворяющего
        /// предикату <paramref name="predicate"/>, или значение по умолчанию для типа <typeparamref name="TResult"/>, если
        /// ни один элемент предикату не удовлетворяет.
        /// </summary>
        /// <typeparam name="TSource">Тип элементов, по которым производится поиск.</typeparam>
        /// <typeparam name="TResult">Тип результата.</typeparam>
        /// <param name="source">Входная последовательность.</param>
        /// <param name="predicate">Предикат, проверяющий входную последовательность.</param>
        /// <param name="resultSelector">Функция для извлечения результата из найденного элемента.</param>
        /// <returns>
        /// Результат, возвращённый <paramref name="resultSelector"/>, если элемент найден.
        /// В противном случае значение по умолчанию для типа <typeparamref name="TResult"/>.
        /// </returns>
        public static TResult FirstOrDefault<TSource, TResult>(
            [NotNull] this IEnumerable<TSource> source,
            [NotNull] Func<TSource, bool> predicate,
            [NotNull] Func<TSource, TResult> resultSelector)
        {
            return FirstOrDefault(source, predicate, resultSelector, default(TResult));
        }

        /// <summary>
        /// Преобразовать последовательность <paramref name="source"/> с помощью <paramref name="selector"/> в набор последовательностей
        /// и объединить последовательности в одну, разделяя их <paramref name="separator"/>.
        /// </summary>
        /// <typeparam name="TSource">Тип элементов исходной последовательности.</typeparam>
        /// <typeparam name="TResult">Тип элементов результирующей последовательности.</typeparam>
        /// <param name="source">Исходная последовательность.</param>
        /// <param name="selector">Функция для преобразования исходных элементов в последовательности.</param>
        /// <param name="separator">Разделитель между объединёнными последовательностями.</param>
        /// <returns>Объединённая последовательность.</returns>
        public static IEnumerable<TResult> SelectManyWithSeparator<TSource, TResult>(
            [NotNull] this IEnumerable<TSource> source,
            [NotNull] Func<TSource, IEnumerable<TResult>> selector,
            [NotNull] IEnumerable<TResult> separator)
        {
            int i = 0;
            foreach (TSource sub in source)
            {
                if (i++ > 0)
                    foreach (TResult item in separator)
                        yield return item;
                foreach (TResult item in selector(sub))
                    yield return item;
            }
        }

        /// <summary>
        /// Преобразовать последовательность <paramref name="source"/> с помощью <paramref name="selector"/> в набор последовательностей
        /// и объединить последовательности в одну, разделяя их <paramref name="separator"/>.
        /// </summary>
        /// <typeparam name="TSource">Тип элементов исходной последовательности.</typeparam>
        /// <typeparam name="TResult">Тип элементов результирующей последовательности.</typeparam>
        /// <param name="source">Исходная последовательность.</param>
        /// <param name="selector">Функция для преобразования исходных элементов в последовательности.</param>
        /// <param name="separator">Разделитель между объединёнными последовательностями.</param>
        /// <returns>Объединённая последовательность.</returns>
        public static IEnumerable<TResult> SelectManyWithSeparator<TSource, TResult>(
            [NotNull] this IEnumerable<TSource> source,
            [NotNull] Func<TSource, IEnumerable<TResult>> selector,
            [NotNull] TResult separator)
        {
            int i = 0;
            foreach (TSource sub in source)
            {
                if (i++ > 0)
                    yield return separator;
                foreach (TResult item in selector(sub))
                    yield return item;
            }
        }

        /// <summary>
        /// Преобразовать последовательность <paramref name="source"/> с помощью <paramref name="selector"/>
        /// и разделить элементы <paramref name="separator"/>.
        /// </summary>
        /// <typeparam name="TSource">Тип элементов исходной последовательности.</typeparam>
        /// <typeparam name="TResult">Тип элементов результирующей последовательности.</typeparam>
        /// <param name="source">Исходная последовательность.</param>
        /// <param name="selector">Функция для преобразования исходных элементов в последовательности.</param>
        /// <param name="separator">Функция, возвращающая разделитель между элементами. Параметры: элемент, предшествующий разделителю, и элемент, следующий за разделителем.</param>
        /// <returns>Объединённая последовательность.</returns>
        public static IEnumerable<TResult> SelectWithSeparator<TSource, TResult>(
            [NotNull] this IEnumerable<TSource> source,
            [NotNull] Func<TSource, TResult> selector,
            [NotNull] Func<TSource, TSource, TResult> separator)
        {
            int i = 0;
            TSource prevSub = default(TSource);
            foreach (TSource sub in source)
            {
                if (i++ > 0)
                    yield return separator(prevSub, sub);
                yield return selector(sub);
                prevSub = sub;
            }
        }

        public static double AverageOrDefault([NotNull] this IEnumerable<double> source)
        {
            if (source == null)
                throw new ArgumentNullException("source");

            var sum = .0;
            var count = 0L;
            foreach (var item in source)
            {
                sum += item;
                count += 1L;
            }
            if (count <= 0L)
            {
                return .0;
            }
            return (sum / count);
        }

        public static decimal AverageOrDefault([NotNull] this IEnumerable<decimal> source)
        {
            if (source == null)
                throw new ArgumentNullException("source");

            var sum = 0m;
            var count = 0L;
            foreach (var item in source)
            {
                sum += item;
                count += 1L;
            }
            if (count <= 0L)
            {
                return decimal.Zero;
            }
            return (sum / count);
        }

        public static decimal AverageOrDefault<TSource>([NotNull] this IEnumerable<TSource> source, [NotNull] Func<TSource, decimal> selector)
        {
            return source.Select(selector).AverageOrDefault();
        }

        /// <summary>
        /// Сортирует элементы последовательности, в зависимости от порядка сортировки.
        /// </summary>
        /// <typeparam name="TSource">Тип элементов исходной последовательности.</typeparam>
        /// <typeparam name="TKey">Тип поля сортировки.</typeparam>
        /// <param name="list">Исходная последовательность.</param>
        /// <param name="func">Функция определяющая элементы сортировки.</param>
        /// <param name="ascending">Порядок сортировки.</param>
        /// <returns></returns>
        public static IEnumerable<TSource> SortByOrder<TSource, TKey>([NotNull] this IEnumerable<TSource> list, [NotNull] Func<TSource, TKey> func, bool ascending)
        {
            return ascending ? list.OrderBy(func) : list.OrderByDescending(func);
        }

        /// <summary>
        /// Сортирует коллекцию объектов по значению некоторого булевого свойства (или выражения, полученного на основе объекта) 
        /// по возрастанию - сначала <c>false</c>, затем <c>true</c>.
        /// </summary>
        /// <typeparam name="T">Тип сравниваемых объектов.</typeparam>
        /// <param name="source">Список сортируемых объектов.</param>
        /// <param name="boolPropertySelector">Делегат для получения значения свойства (или выражения) объекта, по которому производится сравнение.</param>
        /// <remarks>
        /// Работа метода напоминает <see cref="Enumerable.OrderBy{TSource,TKey}(System.Collections.Generic.IEnumerable{TSource},System.Func{TSource,TKey})"/> за исключением того, что сортируется только по булевому выражению, за время O(n).
        /// Наиболее оптимально передавать такой <paramref name="boolPropertySelector"/>, который чаще будет равен <c>false</c> на входном списке объектов.
        /// </remarks>
        [NotNull]
        public static IEnumerable<T> BinaryOrderBy<T>([NotNull] this IEnumerable<T> source, [NotNull] Func<T, bool> boolPropertySelector)
        {
            if (source == null)
                throw new ArgumentNullException("source");
            if (boolPropertySelector == null)
                throw new ArgumentNullException("boolPropertySelector");

            var itemsWithTrue = new List<T>();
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

        public static TimeSpan Sum([NotNull] this IEnumerable<TimeSpan> seq)
        {
            if (seq == null)
                throw new ArgumentNullException("seq");

            return seq.Aggregate(TimeSpan.Zero, (subTotal, item) => subTotal + item);
        }

        /// <summary>
        /// Делит элементы исходного списка по двум отдельным спискам по предикату.
        /// </summary>        
        /// <param name="source">Исходный список.</param>
        /// <param name="filter">Предикат, определяющий, в какой список попадёт элемент.</param>
        /// <param name="matchingItems">Элементы, удовлетворяющие предикату.</param>
        /// <param name="nonMatchingItems">Элементы, не удовлетворяющие предикату.</param>
        public static void Split<T>([NotNull] this IEnumerable<T> source, Func<T, bool> filter, out List<T> matchingItems, out List<T> nonMatchingItems)
        {
            matchingItems = new List<T>();
            nonMatchingItems = new List<T>();
            foreach (var item in source)
                if (filter(item))
                    matchingItems.Add(item);
                else
                    nonMatchingItems.Add(item);
        }

        /// <summary>
        /// Делит элементы исходного списка по двум отдельным спискам по типу.
        /// </summary>        
        /// <typeparam name="T">Тип элементов исходного списка.</typeparam>
        /// <typeparam name="U">Тип элементов, которые нужно выделить их исходного списка.</typeparam>
        /// <param name="source">Исходный список.</param>        
        /// <param name="matchingItems">Элементы, являющиеся заданным типом <typeparamref name="U"/>.</param>
        /// <param name="nonMatchingItems">Элементы, не являющиеся заданным типом <typeparamref name="U"/>.</param>
        public static void Split<T, U>([NotNull] this IEnumerable<T> source, out List<U> matchingItems, out List<T> nonMatchingItems)
            where U : T
        {
            matchingItems = new List<U>();
            nonMatchingItems = new List<T>();
            foreach (var item in source)
                if (item is U)
                    matchingItems.Add((U)item);
                else
                    nonMatchingItems.Add(item);
        }

        /// <summary>
        /// Получает все положения элемента <paramref name="element"/> в последовательности <paramref name="sequence"/>.
        /// Равенство проверяется методом TSource.Equals.
        /// </summary>
        /// <typeparam name="T">Тип элементов в последовательности <paramref name="sequence"/>.</typeparam>
        /// <param name="sequence">Последовательность, по которой производится поиск.</param>
        /// <param name="element">Искомый элемент.</param>
        /// <returns>Все положения элемента в последовательности.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="sequence"/><c> == null</c>.
        /// </exception>
        [NotNull]
        public static IEnumerable<int> IndexesOf<T>([NotNull] this IEnumerable<T> sequence, T element)
        {
            if (sequence == null)
                throw new ArgumentNullException("sequence");
            int i = 0;
            foreach (var item in sequence)
            {
                if (element.Equals(item))
                    yield return i;
                i++;
            }
        }

        [NotNull]
        public static HashSet<T> ToHashSet<T>([NotNull] this IEnumerable<T> sequence)
        {
            if (sequence == null)
                throw new ArgumentNullException("sequence");

            return new HashSet<T>(sequence);
        }

        /// <param name="sequence">Последовательность, элементы которой будут добавлены в множество</param>
        /// <param name="equalityComparer">Comparer для элементов, будет использован  в качестве Comparer в созданном множестве.
        /// Если <c>null</c> - будет использован <see cref="Comparer&lt;T&gt;.Default"/>.  
        /// </param>
        [NotNull, Pure]
        public static HashSet<T> ToHashSet<T>([NotNull, InstantHandle] this IEnumerable<T> sequence, [CanBeNull]IEqualityComparer<T> equalityComparer)
        {
            if (sequence == null)
                throw new ArgumentNullException("sequence");

            return new HashSet<T>(sequence, equalityComparer);
        }

        [NotNull]
        public static HashSet<TResult> ToHashSet<TSource, TResult>([NotNull] this IEnumerable<TSource> source, [NotNull] Func<TSource, TResult> resultSelector)
        {
            return source.Select(resultSelector).ToHashSet();
        }

        [NotNull]
        public static TResult[] ToArray<TSource, TResult>([NotNull] this IEnumerable<TSource> source, [NotNull] Func<TSource, TResult> resultSelector)
        {
            if (source == null)
                throw new ArgumentNullException("source");
            if (resultSelector == null)
                throw new ArgumentNullException("resultSelector");

            return source.Select(resultSelector).ToArray();
        }

        /// <summary>
        /// Возвращает для каждого существующего в <paramref name="dictionary"/> ключа из <paramref name="keys"/>
        /// соответствующее значение.
        /// </summary>
        /// <typeparam name="T">Тип ключа</typeparam>
        /// <typeparam name="U">Тип значения</typeparam>
        /// <param name="keys">Ключи</param>
        /// <param name="dictionary">Словарь</param>
        /// <returns>Набор значений из <paramref name="dictionary"/> для ключей из <paramref name="keys"/>.</returns>
        [NotNull]
        public static IEnumerable<U> SelectValuesForExistingKeys<T, U>([NotNull] this IEnumerable<T> keys, [NotNull] IDictionary<T, U> dictionary)
        {
            if (keys == null)
                throw new ArgumentNullException("keys");
            if (dictionary == null)
                throw new ArgumentNullException("dictionary");

            return keys.SelectMany(key =>
                                   {
                                       U value;
                                       return dictionary.TryGetValue(key, out value) ? value.AsSequence() : Enumerable.Empty<U>();
                                   });
        }

        public static bool SetEqual<T>([NotNull] this IEnumerable<T> first, [NotNull] IEnumerable<T> second)
        {
            if (first == null)
                throw new ArgumentNullException("first");
            if (second == null)
                throw new ArgumentNullException("second");

            return new HashSet<T>(first).SetEquals(second);
        }

        [NotNull]
        public static IEnumerable<T> Union<T, U>([NotNull] this IEnumerable<T> first, [NotNull] IEnumerable<T> second, [NotNull] Func<T, U> getKey)
        {
            if (first == null) throw new ArgumentNullException("first");
            if (second == null) throw new ArgumentNullException("second");
            if (getKey == null) throw new ArgumentNullException("getKey");

            return first.Union(second, new EqualityComparerByKey<T, U>(getKey));
        }

        [NotNull]
        public static IEnumerable<T> Except<T, U>([NotNull] this IEnumerable<T> first, [NotNull] IEnumerable<T> second, [NotNull] Func<T, U> getKey)
        {
            if (first == null) throw new ArgumentNullException("first");
            if (second == null) throw new ArgumentNullException("second");
            if (getKey == null) throw new ArgumentNullException("getKey");

            return first.Except(second, new EqualityComparerByKey<T, U>(getKey));
        }

        [NotNull]
        public static IEnumerable<T> Intersect<T, U>([NotNull] this IEnumerable<T> first, [NotNull] IEnumerable<T> second, [NotNull] Func<T, U> getKey)
        {
            if (first == null) throw new ArgumentNullException("first");
            if (second == null) throw new ArgumentNullException("second");
            if (getKey == null) throw new ArgumentNullException("getKey");

            return first.Intersect(second, new EqualityComparerByKey<T, U>(getKey));
        }

        [NotNull]
        public static IEnumerable<U> UpCast<T, U>([NotNull] this IEnumerable<T> sequence) where T : U
        {
            return sequence.Cast<U>();
        }

        public static void DisposeItems<T>([NotNull] this IEnumerable<T> items)
            where T : IDisposable
        {
            items.ForEach(item => item.Dispose());
        }

        /// <summary>
        /// <para>Делает поверхностную копию заданного фрагмента списка</para>
        /// <para>Обертка вокруг одноименного метода класса <see cref="System.Collections.Generic.List{T}" /></para>
        /// </summary>
        /// <param name="items">Список</param>
        /// <param name="index">Индекс начала диапазона</param>
        /// <param name="count">Количество элементов диапазона</param>
        public static List<T> GetRange<T>([NotNull] this IEnumerable<T> items, int index, int count)
        {
            return new List<T>(items).GetRange(index, count);
        }
    }
}