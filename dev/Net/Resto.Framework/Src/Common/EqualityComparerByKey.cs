using System;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public sealed class EqualityComparerByKey<T, U> : IEqualityComparer<T>
    {
        private readonly Func<T, U> getKey;
        private static readonly EqualityComparer<U> keysComparer = EqualityComparer<U>.Default;

        public EqualityComparerByKey([NotNull] Func<T, U> getKey)
        {
            if (getKey == null) throw new ArgumentNullException("getKey");

            this.getKey = getKey;
        }

        public bool Equals(T x, T y)
        {
            return keysComparer.Equals(getKey(x), getKey(y));
        }

        public int GetHashCode(T obj)
        {
            return keysComparer.GetHashCode(getKey(obj));
        }
    }
}
