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

        public T TryGetPersistedEntity<T>(Guid id) where T : PersistedEntity
        {
            return id != Guid.Empty ? (T)GetPersistedEntity(id, typeof(T)) : null;
        }

        public abstract void OnDeserialized(PersistedEntity entity);

        public virtual bool ContainsChildEntity(Guid entityId)
        {
            return childEntities.ContainsKey(entityId);
        }

        public virtual Entity GetChildEntity(Guid entityId)
        {
            return childEntities[entityId];
        }

        public virtual void SetChildEntity(Guid entityId, Entity entity)
        {
            childEntities[entityId] = entity;
        }

        public virtual bool SaveZeroChildEntities
        {
            get { return false; }
        }
    }
}