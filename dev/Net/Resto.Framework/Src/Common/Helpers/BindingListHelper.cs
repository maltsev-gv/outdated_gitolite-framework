using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public static class BindingListHelper
    {
        /// <summary>
        /// Массово вызвать обработчик для каждого элемента коллекции
        /// </summary>
        /// <typeparam name="TItem">Тип элементов в коллекции.</typeparam>
        /// <param name="list">Изменяемая коллекция.</param>
        /// <param name="action">Обработчик, изменяющий элементы коллекции</param>
        public static void ExecuteBulk<TItem>([NotNull] this BindingList<TItem> list, [NotNull] Action<TItem> action)
        {
            list.RaiseListChangedEvents = false;
            list.ForEach(action);
            list.RaiseListChangedEvents = true;
            list.ResetBindings();
        }

        /// <summary>
        /// Заменить содержимое коллекции перечислением элементов.
        /// </summary>
        /// <typeparam name="TItem">Тип элементов в коллекции.</typeparam>
        /// <typeparam name="TAddedItem">Тип добавляемых элементов - подтип типа элементов коллекции</typeparam>
        /// <param name="list">Изменяемая коллекция.</param>
        /// <param name="items">Элементы.</param>
        public static void SetBulk<TItem, TAddedItem>([NotNull] this BindingList<TItem> list, [NotNull] IEnumerable<TAddedItem> items)
            where TAddedItem : TItem
        {
            list.RaiseListChangedEvents = false;
            list.Clear();
            list.AddRange(items);
            list.RaiseListChangedEvents = true;
            list.ResetBindings();
        }

        /// <summary>
        /// Удалить перечисление элементов из коллекции.
        /// </summary>
        /// <typeparam name="T">Тип элементов в коллекции.</typeparam>
        /// <param name="list">Изменяемая коллекция.</param>
        /// <param name="items">Удаляемые элементы.</param>
        public static void RemoveBulk<T>([NotNull] this BindingList<T> list, [NotNull] IEnumerable<T> items)
        {
            list.RaiseListChangedEvents = false;
            foreach (var item in items)
                list.Remove(item);
            list.RaiseListChangedEvents = true;
            list.ResetBindings();
        }
    }
}