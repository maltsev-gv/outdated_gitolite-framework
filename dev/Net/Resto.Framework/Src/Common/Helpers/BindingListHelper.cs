using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public static class BindingListHelper
    {
        public class BindingListBulkOperation<T> : IDisposable
        {
            private bool suspendedEvents;
            private bool forceResetBindings = true;
            private readonly BindingList<T> list;

            public BindingListBulkOperation(BindingList<T> list)
            {
                this.list = list;
                this.suspendedEvents = list.RaiseListChangedEvents;
                list.RaiseListChangedEvents = false;
            }

            public void Dispose()
            {
                if (suspendedEvents)
                {
                    list.RaiseListChangedEvents = true;
                    if (forceResetBindings)
                    {
                        list.ResetBindings();
                    }
                }
            }

            public void PreventResetBindings()
            {
                forceResetBindings = false;
            }
        }

        public static BindingListBulkOperation<T> GetBulkWrapper<T>(this BindingList<T> list)
        {
            return new BindingListBulkOperation<T>(list);
        }

        /// <summary>
        /// Массово обработать коллекцию. Если коллекция уже массово обрабатывается - просто вызовет обработчик.
        /// В противном случае, предотвратит вызов ListChanged event'ов на протяжении работы, после чего вызовет ResetBindings() коллекции.
        /// </summary>
        /// <typeparam name="TItem">Тип элементов в коллекции.</typeparam>
        /// <param name="list">Изменяемая коллекция.</param>
        /// <param name="action">Обработчик коллекции</param>
        public static void WrapBulkAction<TItem>(
            this BindingList<TItem> list, [NotNull] Action<BindingList<TItem>> action)
        {
            bool isRaisingEvents = list.RaiseListChangedEvents;
            list.RaiseListChangedEvents = false;

            action(list);

            if (isRaisingEvents)
            {
                list.RaiseListChangedEvents = true;
                list.ResetBindings();
            }
        }

        /// <summary>
        /// Массово вызвать обработчик для каждого элемента коллекции.
        /// </summary>
        /// <typeparam name="TItem">Тип элементов в коллекции.</typeparam>
        /// <param name="list">Изменяемая коллекция.</param>
        /// <param name="action">Обработчик, изменяющий элементы коллекции</param>
        public static void ExecuteBulk<TItem>([NotNull] this BindingList<TItem> list, [NotNull] Action<TItem> action)
        {
            WrapBulkAction(list, l => l.ForEach(action));
        }

        /// <summary>
        /// Заменить содержимое коллекции перечислением элементов.
        /// </summary>
        /// <typeparam name="TItem">Тип элементов в коллекции.</typeparam>
        /// <typeparam name="TAddedItem">Тип добавляемых элементов - подтип типа элементов коллекции</typeparam>
        /// <param name="list">Изменяемая коллекция.</param>
        /// <param name="items">Элементы.</param>
        public static void SetBulk<TItem, TAddedItem>(
            [NotNull] this BindingList<TItem> list, [NotNull] IEnumerable<TAddedItem> items)
            where TAddedItem : TItem
        {
            WrapBulkAction(list, l =>
            {
                l.Clear();
                l.AddRange(items);
            });
        }

        /// <summary>
        /// Удалить перечисление элементов из коллекции.
        /// </summary>
        /// <typeparam name="T">Тип элементов в коллекции.</typeparam>
        /// <param name="list">Изменяемая коллекция.</param>
        /// <param name="items">Удаляемые элементы.</param>
        public static void RemoveBulk<T>([NotNull] this BindingList<T> list, [NotNull] IEnumerable<T> items)
        {
            WrapBulkAction(list, l =>
            {
                foreach (var item in items)
                    l.Remove(item);
            });
        }
    }
}