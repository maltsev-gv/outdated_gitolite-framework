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

        public bool Deleted
        {
            get { return deleted; }
            set { deleted = value; }
        }

        public long LocalId
        {
            get { return localId; }
            protected set { localId = value; }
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

        public bool Copied
        {
            get { return !EntityManager.INSTANCE.Contains(this); }
        }

        public PersistedEntity CreateCopy()
        {
            return EntityManager.INSTANCE.CreateDetachedCopy(this);
        }

        public DateTime Created
        {
            get { return created; }
            protected set { created = value; }
        }

        public DateTime Modified
        {
            get { return modified; }
            protected set { modified = value; }
        }
    }

}