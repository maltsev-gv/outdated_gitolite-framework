using System;
using Resto.Framework.Xml;

namespace Resto.Framework.Data
{
    public class PersistedEntity : CachedEntity
    {
        private bool deleted;

        private DateTime created = DateTime.Now;
        private DateTime modified = DateTime.Now;

        private long localId = -1;

        private int? lastModifiedHash;

        public bool Deleted
        {
            get { return deleted; }
            set { deleted = value; }
        }

        public long LocalId
        {
            get { return localId; }
            set { localId = value; }
        }

        public int? LastModifiedHash
        {
            get { return lastModifiedHash; }
            set { lastModifiedHash = value; }
        }

        public PersistedEntity()
        {
        }

        public PersistedEntity(Guid id)
            : base(id)
        {
        }

        public override string ToString()
        {
            return XMLConverter.ObjectToString(this);
        }

        public bool IsSavedEntity
        {
            get { return EntityManager.INSTANCE.Contains(Id); }
        }

        public PersistedEntity CreateCopy()
        {
            return EntityManager.INSTANCE.CreateDetachedCopy(this);
        }

        public DateTime Created
        {
            get { return created; }
            set { created = value; }
        }

        public DateTime Modified
        {
            get { return modified; }
            set { modified = value; }
        }

        public virtual void AfterDeserialization()
        {}
    }

}