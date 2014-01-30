using System;
using System.Collections.Generic;

using JetBrains.Annotations;

namespace Resto.Framework.Src.Common
{
    public sealed class ByKeyComparer<TItem, TKey> : IComparer<TItem>
    {
        private readonly Func<TItem, TKey> getKey;
        private readonly IComparer<TKey> keyComparer;

        public ByKeyComparer([NotNull] Func<TItem, TKey> getKey)
        {
            if (getKey == null)
                throw new ArgumentNullException("getKey");

            this.getKey = getKey;
            keyComparer = Comparer<TKey>.Default;
        }

        public int Compare(TItem x, TItem y)
        {
            return keyComparer.Compare(getKey(x), getKey(y));
        }
    }
}