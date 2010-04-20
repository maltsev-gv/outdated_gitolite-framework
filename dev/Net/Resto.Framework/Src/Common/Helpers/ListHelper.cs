using System.Collections.Generic;

namespace Resto.Framework.Common
{
    public static class ListHelper
    {
        public static List<T> Set<T>(this List<T> list, IEnumerable<T> items)
        {
            list.Clear();
            list.AddRange(items);
            return list;
        }

        public static T GetOrDefault<T>(this List<T> list, int index, T defaultValue)
        {
            return 0 <= index && index < list.Count ? list[index] : defaultValue;
        }

        public static T GetOrDefault<T>(this List<T> list, int index)
        {
            return list.GetOrDefault(index, default(T));
        }
    }
}
