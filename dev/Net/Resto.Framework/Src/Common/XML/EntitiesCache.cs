using System;
using System.Collections.Generic;
using Resto.Framework.Data;

namespace Resto.Framework.Xml
{
    public abstract class EntitiesCache
    {
        private readonly Dictionary<Guid, Entity> childEntities = new Dictionary<Guid, Entity>();

        public abstract PersistedEntity CreatePersistedEntity(Guid id, Type type);

        public abstract PersistedEntity GetPersistedEntity(Guid id, Type type);

        public abstract void OnDeserialized(PersistedEntity entity);

        public virtual Dictionary<Guid, Entity> ChildEntities
        {
            get { return childEntities; }
        }

        public virtual bool SaveZeroChildEntities
        {
            get { return false; }
        }
    }
}