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
    }
}
