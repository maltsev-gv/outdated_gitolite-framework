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
    }
}
