using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using JetBrains.Annotations;
using Resto.Framework.Data;
using Wintellect.PowerCollections;

namespace Resto.Framework.Common
{
    public static class DictionaryHelper
    {
        public static Dictionary<TValue, TKey> Invert<TKey, TValue>(this Dictionary<TKey, TValue> dic)
        {
            var res = new Dictionary<TValue, TKey>(dic.Count);
            res.AddRange(dic.Select(pair => new KeyValuePair<TValue, TKey>(pair.Value, pair.Key)));
            return res;
        }

        public static void AddRange<TKey, TValue>(this Dictionary<TKey, TValue> dic,
            IEnumerable<KeyValuePair<TKey, TValue>> pairs)
        {
            pairs.ForEach(pair => dic.Add(pair.Key, pair.Value));
        }

        public static void AddRange<TKey, TValue>(this Dictionary<TKey, TValue> dic,
            IEnumerable<TValue> list, Func<TValue, TKey> selectKeyPredicate)
        {
            list.ForEach(listElement => dic.Add(selectKeyPredicate(listElement), listElement));
        }

        public static void AddRange<TValue>(this Dictionary<Guid, TValue> dic, IEnumerable<TValue> list) where TValue : Entity
        {
            dic.AddRange(list, value => value.Id);
        }

        /// <summary>
        /// Заменить содержимое словаря.
        /// </summary>
        public static void Set<TKey, TValue>([NotNull] this Dictionary<TKey, TValue> dic, [NotNull] IEnumerable<KeyValuePair<TKey, TValue>> pairs)
        {
            dic.Clear();
            dic.AddRange(pairs);
        }

        public static void Set<TKey, TValue>([NotNull] this Dictionary<TKey, TValue> dic, [NotNull] IEnumerable<TValue> list,
            Func<TValue, TKey> selectKeyPredicate)
        {
            dic.Clear();
            dic.AddRange(list, selectKeyPredicate);
        }

        public static void Set<TValue>([NotNull] this Dictionary<Guid, TValue> dic, [NotNull] IEnumerable<TValue> list) where TValue : Entity
        {
            dic.Set(list, value => value.Id);
        }

        public static void Remove<TKey, TValue>(this Dictionary<TKey, TValue> dic,
            Func<KeyValuePair<TKey, TValue>, bool> predicate)
        {
            foreach (var key in dic.Where(predicate).Select(pair => pair.Key).ToList())
            {
                dic.Remove(key);
            }
        }

        /// <summary>
        /// Removes the elements range with the specified keys from the IDictionary&lt;TKey,TValue&gt;.
        /// </summary>
        /// <param name="dictionary"></param>
        /// <param name="keys">Keys of the elements to remove.</param>
        /// <exception cref="T:System.ArgumentNullException"><paramref name="keys"/> is null.</exception>
        /// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.IDictionary`2"/> is read-only.</exception>
        public static void RemoveRange<TKey, TValue>([NotNull] this IDictionary<TKey, TValue> dictionary, [NotNull] IEnumerable<TKey> keys)
        {
            keys.ForEach(key => dictionary.Remove(key));
        }

        public static TValue GetOrAdd<TKey, TValue>(this IDictionary<TKey, TValue> dict, TKey key, Func<TKey, TValue> valueFactory)
        {
            Contract.Requires(dict != null);
            Contract.Requires(key != null);
            Contract.Requires(valueFactory != null);

            TValue value;
            if (!dict.TryGetValue(key, out value))
            {
                value = valueFactory(key);
                dict.Add(key, value);
            }
            return value;
        }

        public static TValue GetOrDefault<TKey, TValue>(this IDictionary<TKey, TValue> dic, TKey key, TValue defaultValue)
        {
            TValue value;
            return dic.TryGetValue(key, out value) ? value : defaultValue;
        }

        public static TValue? GetOrDefault<TKey, TValue>(this IDictionary<TKey, TValue> dic, TKey key, TValue? defaultValue) where TValue : struct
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

        public static Maybe<TValue> TryGetValue<TKey, TValue>([NotNull] this IDictionary<TKey, TValue> dictionary, [NotNull] TKey key)
        {
            if (dictionary == null)
                throw new ArgumentNullException("dictionary");

            TValue value;
            return dictionary.TryGetValue(key, out value) ? value : Maybe<TValue>.Empty;
        }

        /// <summary>
        /// Объединить несколько словарей в один.
        /// </summary>
        /// <remarks>При дублировании ключей будет браться одно из значений. Результат помещается в новый словарь.</remarks>
        /// <typeparam name="TKey">Тип ключа.</typeparam>
        /// <typeparam name="TValue">Тип значения.</typeparam>
        /// <param name="original">Начальный словарь.</param>
        /// <param name="dictionaries">Объединяемые словари.</param>
        /// <returns>Объединенный словарь.</returns>
        public static IDictionary<TKey, TValue> Merge<TKey, TValue>(
            this IDictionary<TKey, TValue> original, params IDictionary<TKey, TValue>[] dictionaries)
        {
            IDictionary<TKey, TValue> merged = new Dictionary<TKey, TValue>(original);
            foreach (var pair in dictionaries.SelectMany(dictionary => dictionary))
            {
                merged[pair.Key] = pair.Value;
            }
            return merged;
        }

        public static IDictionary<TKey, TValue> AsReadOnly<TKey, TValue>([NotNull] this  IDictionary<TKey, TValue> dictionary)
        {
            if (dictionary == null)
                throw new ArgumentNullException("dictionary");

            return Algorithms.ReadOnly(dictionary);
        }
    }
}
