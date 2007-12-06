using System;
using System.Collections.Generic;
using Resto.Framework.Data;

namespace Resto.Framework.Xml
{
    public class UpdateEntitiesCache : EntitiesCache
    {
        /** Entities which were created during deserialization. */
        private readonly Dictionary<Guid, PersistedEntity> persistedEntities = new Dictionary<Guid, PersistedEntity>();
        /** Entities which were created, but weren't initialized. */
        private readonly Dictionary<Guid, PersistedEntity> uninitializedEntities = new Dictionary<Guid, PersistedEntity>();
        private readonly BaseEntityManager em;

        public UpdateEntitiesCache(BaseEntityManager em)
        {
            this.em = em;
        }

        public override PersistedEntity CreatePersistedEntity(Guid id, Type type)
        {
            if (persistedEntities.ContainsKey(id))
            {
                return persistedEntities[id];
            }
            else
            {
                CompoundConverter converter = (CompoundConverter)XMLConverter.GetConverter(type);
                PersistedEntity entity = (PersistedEntity)converter.ConstructObject();
                CompoundConverter.idField.SetValue(entity, id);
                persistedEntities[id] = entity;
                uninitializedEntities[id] = entity;
                return entity;
            }
        }

        public override PersistedEntity GetPersistedEntity(Guid id, Type type)
        {
            if (em.Contains(id))
            {
                return em.Get(id);
            }
            else
            {
                return CreatePersistedEntity(id, type);
            }
        }

        public override void OnDeserialized(PersistedEntity entity)
        {
            uninitializedEntities.Remove(entity.Id);
        }

        public void AddUninitializedEntity(PersistedEntity entity)
        {
            uninitializedEntities[entity.Id] = entity;
        }

        public Dictionary<Guid, PersistedEntity> UninitializedEntities
        {
            get { return uninitializedEntities; }
        }

        public Dictionary<Guid, PersistedEntity> PersistedEntities
        {
            get { return persistedEntities; }
        }
    }

}