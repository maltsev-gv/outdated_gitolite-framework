using System;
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

        public static IEnumerable<TSource> TakeFrom<TSource>([NotNull]this IList<TSource> source, int index)
        {
            if (index < 0 || index >= source.Count)
                throw new ArgumentOutOfRangeException("index");
            for (int i = index; i < source.Count; i++)
                yield return source[i];
        }

        public static IEnumerable<TSource> TakeFromReverse<TSource>([NotNull]this IList<TSource> source, int index)
        {
            if (index < 0 || index >= source.Count)
                throw new ArgumentOutOfRangeException("index");
            for (int i = index; i >=0; i--)
                yield return source[i];
        }
    }
}