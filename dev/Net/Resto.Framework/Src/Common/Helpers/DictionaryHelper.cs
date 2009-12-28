using System;
using System.Collections.Generic;
using System.Linq;

namespace Resto.Framework.Common
{
    public static class DictionaryHelper
    {
        public static Dictionary<TValue, TKey> Invert<TKey, TValue>(this Dictionary<TKey, TValue> dic)
        {
            var res = new Dictionary<TValue, TKey>();
            res.AddRange(dic.Select(pair => new KeyValuePair<TValue, TKey>(pair.Value, pair.Key)));
            return res;
        }

        public static void AddRange<TKey, TValue>(this Dictionary<TKey, TValue> dic,
            IEnumerable<KeyValuePair<TKey, TValue>> pairs)
        {
            pairs.ForEach(pair => dic.Add(pair.Key, pair.Value));
        }

        public static void Remove<TKey, TValue>(this Dictionary<TKey, TValue> dic,
            Func<KeyValuePair<TKey, TValue>, bool> predicate)
        {
            foreach (var key in dic.Where(predicate).Select(pair => pair.Key).ToList())
            {
                dic.Remove(key);
            }
        }

        public static TValue GetOrDefault<TKey, TValue>(this IDictionary<TKey, TValue> dic, TKey key, TValue defaultValue)
        {
            TValue value;
            return dic.TryGetValue(key, out value) ? value : defaultValue;
        }

        public static TValue GetOrDefault<TKey, TValue>(this IDictionary<TKey, TValue> dic, TKey key)
        {
            TValue value;
            dic.TryGetValue(key, out value);
            return value;
        }
    }
}
