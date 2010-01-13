using System;
using System.Collections.Generic;
using Resto.Framework.Data;

namespace Resto.Framework.Xml
{
    public class UpdateEntitiesCache : EntitiesCache
    {
        /** Entities which were created during deserialization. */
        private readonly IBaseEntityManager em;
        private readonly Dictionary<Guid, PersistedEntity> persistedEntities = new Dictionary<Guid, PersistedEntity>();
        /** Entities which were created, but weren't initialized. */

        private readonly Dictionary<Guid, PersistedEntity> uninitializedEntities =
            new Dictionary<Guid, PersistedEntity>();

        public UpdateEntitiesCache(IBaseEntityManager em)
        {
            this.em = em;
        }

        public Dictionary<Guid, PersistedEntity> UninitializedEntities
        {
            get { return uninitializedEntities; }
        }

        public Dictionary<Guid, PersistedEntity> PersistedEntities
        {
            get { return persistedEntities; }
        }

        public override PersistedEntity CreatePersistedEntity(Guid id, Type type)
        {
            PersistedEntity result;
            if (persistedEntities.TryGetValue(id, out result))
            {
                return result;
            }

            var converter = (CompoundConverter) XMLConverter.GetConverter(type);
            result = (PersistedEntity) converter.ConstructObject();
            CompoundConverter.idField.SetValue(result, id);
            persistedEntities[id] = result;
            uninitializedEntities[id] = result;
            return result;
        }

        public override PersistedEntity GetPersistedEntity(Guid id, Type type)
        {
            if (type.IsInterface)
                throw new ArgumentException("Interfaces are not supported, use class type.");
            if ((em != null) && (em.Contains(id)))
            {
                return em.Get(id);
            }
            return CreatePersistedEntity(id, type);
        }

        public override void OnDeserialized(PersistedEntity entity)
        {
            uninitializedEntities.Remove(entity.Id);
        }

        public void AddUninitializedEntity(PersistedEntity entity)
        {
            uninitializedEntities[entity.Id] = entity;
        }
    }
}