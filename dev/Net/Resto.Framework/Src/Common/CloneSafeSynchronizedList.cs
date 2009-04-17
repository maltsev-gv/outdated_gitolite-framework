namespace System.Collections.Generic
{

    public class DeepCloneSafeSynchronizedList<T> : CloneSafeSynchronizedList<T> where T : ICloneable
    {
        public DeepCloneSafeSynchronizedList()
        {
        }

        protected DeepCloneSafeSynchronizedList(object syncRoot, IEnumerable<T> list)
            : base(syncRoot, list)
        {
        }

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
    public class CloneSafeSynchronizedList<T> : SynchronizedCollection<T>, ICloneable
    {
        #region Contructors

        public CloneSafeSynchronizedList()
        {

        }

        protected CloneSafeSynchronizedList(object syncRoot, IEnumerable<T> list)
            : base(syncRoot, list)
        {

        }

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
}