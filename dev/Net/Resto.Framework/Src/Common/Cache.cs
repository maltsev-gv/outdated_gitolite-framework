using System;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public class Cache<TKey, TValue>
    {
        #region Fields
        private readonly Dictionary<TKey, TValue> cache = new Dictionary<TKey, TValue>();

        private readonly Func<TKey, TValue> evaluator;
        #endregion

        #region Ctor
        public Cache([NotNull] Func<TKey, TValue> evaluator)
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
                var inCache = cache.TryGetValue(key, out val);

                if (inCache)
                    return val;

                val = evaluator(key);
                cache.Add(key, val);

                return val;
            }
        }
        #endregion
    }
}
