using System;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public sealed class EqualityComparerByKey<TObject, TKey> : IEqualityComparer<TObject>
    {
        private readonly Func<TObject, TKey> getKey;
        private readonly EqualityComparer<TKey> keysComparer;

        public EqualityComparerByKey([NotNull] Func<TObject, TKey> getKey)
        {
            if (getKey == null)
                throw new ArgumentNullException("getKey");

            this.getKey = getKey;
            keysComparer =  EqualityComparer<TKey>.Default;
        }

        public EqualityComparerByKey([NotNull] Func<TObject, TKey> getKey, EqualityComparer<TKey> keysComparer)
        {
            if (getKey == null)
                throw new ArgumentNullException("getKey");

            if (keysComparer == null)
                throw new ArgumentNullException("keysComparer");

            this.getKey = getKey;
            this.keysComparer = keysComparer;
        }

        public bool Equals(TObject x, TObject y)
        {
            return keysComparer.Equals(getKey(x), getKey(y));
        }

        public int GetHashCode(TObject obj)
        {
            return keysComparer.GetHashCode(getKey(obj));
        }
    }

    public static class EqualityComparerByKey
    {
        [NotNull]
        public static IEqualityComparer<TObject> Create<TObject, TKey>([NotNull] Func<TObject, TKey> getKey)
        {
            return new EqualityComparerByKey<TObject, TKey>(getKey);
        }

        [NotNull]
        public static IEqualityComparer<TObject> Create<TObject, TKey>([NotNull] Func<TObject, TKey> getKey, EqualityComparer<TKey> keysComparer)
        {
            return new EqualityComparerByKey<TObject, TKey>(getKey, keysComparer);
        }

    }
}
