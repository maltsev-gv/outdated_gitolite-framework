using JetBrains.Annotations;
using System.Collections.Generic;
namespace Resto.Framework.Common
{
    /// <summary>
    /// Класс-расширитель для <see cref="IList{T}"/>
    /// </summary>
    public static class ListExtentions
    {
        public static bool CheckIndex<TSource>([NotNull]this IList<TSource> source, int index)
        {
            return index >= 0 && source.Count > index;
        }
    }
}