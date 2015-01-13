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
    }

    public class CloneSafeSynchronizedList<T> : SynchronizedCollection<T>, ICloneableList<T>
    {
        public CloneSafeSynchronizedList()
        { }

        public CloneSafeSynchronizedList(object syncRoot, IEnumerable<T> list)
            : base(syncRoot, list)
        { }

        public ICloneableList<T> Clone()
        {
            return (ICloneableList<T>)GetClone();
        }

        protected virtual object GetClone()
        {
            lock (SyncRoot)
            {
                return new CloneSafeSynchronizedList<T>(new object(), this);
            }
        }
    }

    public sealed class DeepCloneSafeSynchronizedList<T> : CloneSafeSynchronizedList<T> where T : ICloneable
    {
        public DeepCloneSafeSynchronizedList()
        { }

        public DeepCloneSafeSynchronizedList(object syncRoot, IEnumerable<T> list)
            : base(syncRoot, list)
        { }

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
        { }

        public object SyncRoot
        {
            get { return ((ICollection)this).SyncRoot; }
        }
    }
}