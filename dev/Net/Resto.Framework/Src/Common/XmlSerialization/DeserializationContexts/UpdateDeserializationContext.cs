using System;
using System.Collections.Generic;
using System.Linq;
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

        // заморожена ли запись в кэш
        private bool freezed;

        public UpdateDeserializationContext([CanBeNull] IBaseEntityManager entityManager)
        {
            this.entityManager = entityManager;
        }

        [NotNull]
        public IEnumerable<PersistedEntity> UninitializedEntities
        {
            get { return uninitializedEntities.Values; }
        }

        public override PersistedEntity CreatePersistedEntity(Guid id, [NotNull] Type type)
        {
            if (type == null)
                throw new ArgumentNullException("type");

            VerifyIsNotFreezed();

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

            VerifyIsNotFreezed();

            if (entityManager != null && entityManager.Contains(id))
                return entityManager.Get(id);

            return CreatePersistedEntity(id, type);
        }

        public override void OnDeserialized([NotNull] PersistedEntity entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            VerifyIsNotFreezed();

            uninitializedEntities.Remove(entity.Id);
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

        private void VerifyIsNotFreezed()
        {
            if (freezed)
                throw new InvalidOperationException("Cache is already freezed.");
        }

        public void Freeze([NotNull] Type typeOfUninitializedEntitiesToIgnore)
        {
            // TODO Параметр «typeOfUninitializedEntitiesToIgnore» — временное решение, для RMS-35982.
            // TODO Удалить при реализации RMS-35369. 

            if (typeOfUninitializedEntitiesToIgnore == null)
                throw new ArgumentNullException("typeOfUninitializedEntitiesToIgnore");

            VerifyIsNotFreezed();
            freezed = true;

            if (uninitializedEntities.Values.Any(entity => entity.GetType() != typeOfUninitializedEntitiesToIgnore))
                throw new UninitializedEntitiesAfterDeserializationException(uninitializedEntities.Values.Select(entity => Tuples.Pair(entity.Id, entity.GetType())));
        }
    }
}