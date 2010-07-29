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
        [Obsolete("Use 'EnumerableExtensions.ContinueWith' instead")]
        public static IEnumerable<TSource> SequenceAdd<TSource>([NotNull] this IEnumerable<TSource> sequence, TSource item)
        {
            return sequence.ContinueWith(item);
        }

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
        /// Возвращает последовательность, образованную добавлением <paramref name="item"/> в
        /// начало последовательности <paramref name="sequence"/>.
        /// </summary>
        /// <typeparam name="TSource">Тип элементов в последовательности <paramref name="sequence"/>.</typeparam>
        /// <param name="sequence">Последовательность, в начало которой добавляется элемент <paramref name="item"/>.</param>
        /// <param name="item">Добавляемый элемент.</param>
        /// <returns>
        /// Последовательность, образованная добавлением <paramref name="item"/> в
        /// начало последовательности <paramref name="sequence"/>.
        /// </returns>
        /// 
        /// <exception cref="ArgumentNullException">
        /// <paramref name="sequence"/><c> == null</c>.
        /// </exception>
        [Obsolete("Use 'EnumerableEx.StartWith' from 'System.Interactive' instead")]
        public static IEnumerable<TSource> SequenceAddFirst<TSource>([NotNull] this IEnumerable<TSource> sequence, TSource item)
        {
            return sequence.StartWith(item);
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
        /// Преобразует последовательности <paramref name="left"/> и <paramref name="right"/> в последовательность,
        /// полученную преобразованием <paramref name="selector"/> парных элементов исходных последовательностей.
        /// Количество элементов в результирующей последовательности равно количеству элементов в исходной последовательности с минимальной длиной.
        /// </summary>
        /// <typeparam name="TSource1">Тип элементов в последовательности <paramref name="left"/>.</typeparam>
        /// <typeparam name="TSource2">Тип элементов в последовательности <paramref name="right"/>.</typeparam>
        /// <typeparam name="TResult">Тип элементов в результирующей последовательности.</typeparam>
        /// <param name="left">Первая последовательность.</param>
        /// <param name="right">Вторая последовательность.</param>
        /// <param name="selector">
        /// Преобразование, выполняемое над элементами исходных последовательностей для получения результирующей последовательности.
        /// </param>
        /// <returns>
        /// Последовательность, полученная преобразованием <paramref name="selector"/> парных элементов исходных последовательностей.
        /// </returns>
        /// 
        /// <exception cref="ArgumentNullException">
        /// <paramref name="left"/><c> == null</c> или
        /// <paramref name="right"/><c> == null</c> или
        /// <paramref name="selector"/><c> == null</c>.
        /// </exception>
        [Obsolete("Use 'EnumerableEx.Zip' from 'System.Interactive' instead")]
        public static IEnumerable<TResult> Merge<TSource1, TSource2, TResult>([NotNull] this IEnumerable<TSource1> left,
                                                                              [NotNull] IEnumerable<TSource2> right,
                                                                              [NotNull] Func<TSource1, TSource2, TResult> selector)
        {
            return left.Zip(right, selector);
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
        /// Применяет действие <paramref name="function"/> к элементам последовательности <paramref name="sequence"/>.
        /// Возвращает исходную последовательность (когда возвращается элемент [i], обработанной является часть [0;i]).
        /// ВНИМАНИЕ! По результирующей последовательности необходимо проитерироваться, иначе действие не будет выполнено.
        /// Если вызов последний в цепочке, то используйте <see cref="ForEach{TSource}"/>.
        /// </summary>
        /// <typeparam name="TSource">Тип элементов в последовательности <paramref name="sequence"/>.</typeparam>
        /// <param name="sequence">Последовательность, к которой применяется действие.</param>
        /// <param name="function">Применяемое действие.</param>
        /// <returns>Исходная последовательность <paramref name="sequence"/>.</returns>
        [Obsolete("Use 'EnumerableEx.Do' from 'System.Interactive' instead")]
        public static IEnumerable<TSource> SequenceForEach<TSource>([NotNull] this IEnumerable<TSource> sequence,
                                                            [NotNull] Action<TSource> function)
        {
            return sequence.Do(function);
        }

        /// <summary>
        /// Применяет действие <paramref name="function"/> к элементам последовательности <paramref name="sequence"/>.
        /// </summary>
        /// <typeparam name="TSource">Тип элементов в последовательности <paramref name="sequence"/>.</typeparam>
        /// <param name="sequence">Последовательность, к которой применяется действие.</param>
        /// <param name="function">Применяемое действие.</param>
        [Obsolete("Use 'EnumerableEx.Run' from 'System.Interactive' instead")]
        public static void ForEach<TSource>([NotNull] this IEnumerable<TSource> sequence,
                                            [NotNull] Action<TSource> function)
        {
            sequence.Run(function);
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
        /// <param name="list">Исходная последовательность.</param>
        /// <param name="func">Функция определяющая элементы сортировки.</param>
        /// <param name="ascending">Порядок сортировки.</param>
        /// <returns></returns>
        public static IEnumerable<TSource> SortByOrder<TSource>([NotNull] this IEnumerable<TSource> list, [NotNull] Func<TSource, string> func, bool ascending)
        {
            return ascending ? list.OrderBy(func) : list.OrderByDescending(func);
        }

        public static TimeSpan Sum([NotNull] this IEnumerable<TimeSpan> seq)
        {
            if (seq == null)
                throw new ArgumentNullException("seq");

            return seq.Aggregate(TimeSpan.Zero, (subTotal, item) => subTotal + item);
        }

        /// <summary>
        /// Делит элементы исходного список по двум отдельным спискам по предикату.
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
        /// Делит элементы исходного список по двум отдельным спискам по типу.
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
    }
}