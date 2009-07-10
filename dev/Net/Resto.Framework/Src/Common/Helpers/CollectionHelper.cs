using System;
using System.Collections.Generic;

namespace Resto.Framework.Src.Common.Helpers
{
    public static class CollectionHelper
    {
        public static void AddRange<T>(this ICollection<T> list, IEnumerable<T> items)
        {
            foreach (var item in items)
                list.Add(item);
        }

        public static void Set<T>(this ICollection<T> list, IEnumerable<T> items)
        {
            list.Clear();
            list.AddRange(items);
        }

        public static void RemoveAndDispose<T>(this ICollection<T> list, T item)
            where T : IDisposable
        {
            list.Remove(item);
            item.Dispose();
        }

        public static void Remove<T>(this ICollection<T> list, IEnumerable<T> items)
        {
            foreach (T item in items)
            {
                list.Remove(item);
            }
        }

        public static void RemoveAndDispose<T>(this ICollection<T> list, IEnumerable<T> items)
            where T : IDisposable
        {
            foreach (T item in items)
            {
                list.RemoveAndDispose(item);
            }
        }
    }
}
