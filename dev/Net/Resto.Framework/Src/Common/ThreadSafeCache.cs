using System;
using System.Collections.Generic;
using System.Threading;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public class ThreadSafeCache<TKey, TValue>
    {
        #region Fields
        private readonly ReaderWriterLockSlim cacheLock = new ReaderWriterLockSlim();
        private readonly Dictionary<TKey, TValue> cache = new Dictionary<TKey, TValue>();

        private readonly Func<TKey, TValue> evaluator;
        #endregion

        #region Ctor
        public ThreadSafeCache([NotNull] Func<TKey, TValue> evaluator)
        {
            if (evaluator == null)
                throw new ArgumentNullException("evaluator");

            this.evaluator = evaluator;
        }
        #endregion

        #region Props
        public TValue this[TKey key]
        {
            get
            {
                TValue val;

                cacheLock.EnterReadLock();
                var inCache = cache.TryGetValue(key, out val);
                cacheLock.ExitReadLock();

                if (inCache)
                    return val;

                val = evaluator(key);

                cacheLock.EnterWriteLock();
                if (!cache.ContainsKey(key))
                    cache.Add(key, val);
                cacheLock.ExitWriteLock();

                return val;
            }
        }
        #endregion
    }
}
