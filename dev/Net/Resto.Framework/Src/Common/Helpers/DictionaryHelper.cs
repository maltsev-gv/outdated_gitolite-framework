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
            var q = dic.Select(w => w);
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
    }
}
