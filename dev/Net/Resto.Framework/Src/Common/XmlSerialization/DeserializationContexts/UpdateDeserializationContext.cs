using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Resto.Framework.Data;

namespace Resto.Framework.Common.XmlSerialization.DeserializationContexts
{
    public sealed class UpdateDeserializationContext : BaseDeserializationContext
    {
        /** Entities which were created during deserialization. */
        [CanBeNull]
        private readonly IBaseEntityManager entityManager;
        private readonly Dictionary<Guid, PersistedEntity> persistedEntities = new Dictionary<Guid, PersistedEntity>();
        /** Entities which were created, but weren't initialized. */

        private readonly Dictionary<Guid, PersistedEntity> uninitializedEntities =
            new Dictionary<Guid, PersistedEntity>();

        public UpdateDeserializationContext([CanBeNull] IBaseEntityManager entityManager)
        {
            this.entityManager = entityManager;
        }

        public Dictionary<Guid, PersistedEntity> UninitializedEntities
        {
            get { return uninitializedEntities; }
        }

        public Dictionary<Guid, PersistedEntity> PersistedEntities
        {
            get { return persistedEntities; }
        }

        public override PersistedEntity CreatePersistedEntity(Guid id, [NotNull] Type type)
        {
            if (type == null)
                throw new ArgumentNullException("type");

            PersistedEntity result;
            if (persistedEntities.TryGetValue(id, out result))
                return result;

            result = Serializer.CreatePersistedEntity(type);
            result.Id = id;
            persistedEntities[id] = result;
            uninitializedEntities[id] = result;
            return result;
        }

        public override PersistedEntity GetPersistedEntity(Guid id, [NotNull] Type type)
        {
            if (type == null)
                throw new ArgumentNullException("type");
            if (type.IsInterface)
                throw new ArgumentException("Interfaces are not supported, use class type.");

            if (entityManager != null && entityManager.Contains(id))
                return entityManager.Get(id);

            return CreatePersistedEntity(id, type);
        }

        public override void OnDeserialized([NotNull] PersistedEntity entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            uninitializedEntities.Remove(entity.Id);
        }

        public void AddUninitializedEntity([NotNull] PersistedEntity entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            uninitializedEntities[entity.Id] = entity;
        }

        [CanBeNull]
        public PersistedEntity TryGetById(Guid id)
        {
            PersistedEntity result;
            if (persistedEntities.TryGetValue(id, out result))
                return result;

            if (entityManager != null && entityManager.Contains(id))
                return entityManager.Get(id);

            return null;
        }
    }
}