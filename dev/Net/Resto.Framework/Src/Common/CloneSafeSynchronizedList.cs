namespace System.Collections.Generic
{
    public class CloneSafeSynchronizedList<T> : SynchronizedCollection<T>, ICloneable
    {
        #region Contructors

        public CloneSafeSynchronizedList()
        {
            
        }

        private CloneSafeSynchronizedList(object syncRoot, IEnumerable<T> list) : base (syncRoot, list)
        {
            
        }

        #endregion

        #region Implementation of ICloneable

        public object Clone()
        {
            lock (SyncRoot)
            {
                return new CloneSafeSynchronizedList<T>(new object(), this);
            }
        }

        #endregion
    }
}