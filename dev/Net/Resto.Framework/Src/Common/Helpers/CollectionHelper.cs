using System;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public static class CollectionHelper
    {
        /// <summary>
        /// Добавить элементы к коллекции.
        /// </summary>
        /// <typeparam name="TItem">Тип элементов в коллекции.</typeparam>
        /// <typeparam name="TAddedItem">Тип добавляемых элементов - подтип типа элементов коллекции</typeparam>
        /// <param name="list">Изменяемая коллекция.</param>
        /// <param name="items">Добавляемые элементы.</param>
        public static void AddRange<TItem, TAddedItem>([NotNull] this ICollection<TItem> list, [NotNull] IEnumerable<TAddedItem> items)
            where TAddedItem : TItem
        {
            foreach (var item in items)
                list.Add(item);
        }

        /// <summary>
        /// Заменить содержимое коллекции перечислением элементов.
        /// </summary>
        /// <typeparam name="TItem">Тип элементов в коллекции.</typeparam>
        /// <typeparam name="TAddedItem">Тип добавляемых элементов - подтип типа элементов коллекции</typeparam>
        /// <param name="list">Изменяемая коллекция.</param>
        /// <param name="items">Элементы.</param>
        public static void Set<TItem, TAddedItem>([NotNull] this ICollection<TItem> list, [NotNull] IEnumerable<TAddedItem> items)
            where TAddedItem : TItem
        {
            list.Clear();
            list.AddRange(items);
        }

        /// <summary>
        /// Удалить элемент из коллекции и вызвать у него Dispose.
        /// </summary>
        /// <typeparam name="T">Тип элементов в коллекции.</typeparam>
        /// <param name="list">Изменяемая коллекция.</param>
        /// <param name="item">Удаляемый элемент.</param>
        public static void RemoveAndDispose<T>([NotNull] this ICollection<T> list, T item)
            where T : IDisposable
        {
            list.Remove(item);
            item.Dispose();
        }

        /// <summary>
        /// Удалить перечисление элементов из коллекции.
        /// </summary>
        /// <typeparam name="T">Тип элементов в коллекции.</typeparam>
        /// <param name="list">Изменяемая коллекция.</param>
        /// <param name="items">Удаляемые элементы.</param>
        public static void Remove<T>([NotNull] this ICollection<T> list, [NotNull] IEnumerable<T> items)
        {
            foreach (var item in items)
                list.Remove(item);
        }

        /// <summary>
        /// Удалить перечисление элементов из коллекции и вызвать у них Dispose.
        /// </summary>
        /// <typeparam name="T">Тип элементов в коллекции.</typeparam>
        /// <param name="list">Изменяемая коллекция.</param>
        /// <param name="items">Удаляемые элементы.</param>
        public static void RemoveAndDispose<T>([NotNull] this ICollection<T> list, [NotNull] IEnumerable<T> items)
            where T : IDisposable
        {
            foreach (var item in items)
            {
                list.RemoveAndDispose(item);
            }
        }

        /// <summary>
        /// Вызвать у всех эллементов коллекции Dispose и очистить коллекцию.
        /// </summary>
        /// <typeparam name="T">Тип элементов в коллекции.</typeparam>
        /// <param name="list">Изменяемая коллекция.</param>
        public static void DisposeItemsAndClear<T>([NotNull] this ICollection<T> list)
            where T : IDisposable
        {
            list.DisposeItems();
            list.Clear();
        }

        /// <summary>
        /// Вызвать у всех эллементов коллекции Dispose, затем вызывать Dispose у самой коллекции.
        /// </summary>
        /// <typeparam name="T">Тип элементов в коллекции.</typeparam>
        /// <param name="list">Изменяемая коллекция.</param>
        /// <remarks>
        /// Если вынести тип коллекции как тип-параметр метода и задать на нём нужные ограничения,
        /// то компилятор начинает требовать явного указания типов, что неудобно.
        /// </remarks>
        public static void DisposeItemsAndDispose<T>([NotNull] this ICollection<T> list)
            where T : IDisposable
        {
            list.DisposeItems();
            ((IDisposable)list).Dispose();
        }
    }
}