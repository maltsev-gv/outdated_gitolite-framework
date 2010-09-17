using System.Collections.ObjectModel;

namespace System.Collections.Generic
{
    public static class CollectionsHelper
    {
        public static CloneSafeSynchronizedList<T> ToCloneSafeList<T>(this IEnumerable<T> list)
        {
            return new CloneSafeSynchronizedList<T>(new object(), list);
        }

        public static DeepCloneSafeSynchronizedList<T> ToDeepCloneSafeList<T>(this IEnumerable<T> list) where T : ICloneable
        {
            return new DeepCloneSafeSynchronizedList<T>(new object(), list);
        }

        public static CloneSafeSynchronizedDictionary<TKey, TValue> ToDeepCloneSafeDictionary<TKey, TValue>(this IDictionary<TKey, TValue> list)
        {
            var dictionary = new CloneSafeSynchronizedDictionary<TKey, TValue>();
            foreach (var value in new Dictionary<TKey, TValue>(list))
            {
                dictionary[value.Key] = value.Value;
            }
            return dictionary;
        }
    }

    public class CloneSafeSynchronizedList<T> : SynchronizedCollection<T>, IClonebleList<T>
    {
        #region Contructors
        public CloneSafeSynchronizedList()
        {}

        public CloneSafeSynchronizedList(object syncRoot, IEnumerable<T> list)
            : base(syncRoot, list)
        {}
        #endregion

        #region Implementation of ICloneable
        public object Clone()
        {
            return GetClone();
        }

        protected virtual object GetClone()
        {
            lock (SyncRoot)
            {
                return new CloneSafeSynchronizedList<T>(new object(), this);
            }
        }
        #endregion
    }

    public sealed class DeepCloneSafeSynchronizedList<T> : CloneSafeSynchronizedList<T> where T : ICloneable
    {
        public DeepCloneSafeSynchronizedList()
        {}

        public DeepCloneSafeSynchronizedList(object syncRoot, IEnumerable<T> list)
            : base(syncRoot, list)
        {}

        protected override object GetClone()
        {
            lock (SyncRoot)
            {
                var clone = new DeepCloneSafeSynchronizedList<T>();
                foreach (var item in Items)
                {
                    clone.Add((T)item.Clone());
                }
                return clone;
            }
        }
    }

    public sealed class ReadOnlyDeepCloneSafeSynchronizedList<T> : ReadOnlyCollection<T> where T : ICloneable
    {
        public ReadOnlyDeepCloneSafeSynchronizedList(DeepCloneSafeSynchronizedList<T> list)
            : base(list)
        {}

        public object SyncRoot
        {
            get { return ((ICollection)this).SyncRoot; }
        }
    }
}