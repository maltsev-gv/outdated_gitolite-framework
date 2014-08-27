using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Resto.Framework.Data;

namespace Resto.Framework.Common.XmlSerialization.DeserializationContexts
{
    public sealed class UpdateDeserializationContext : BaseDeserializationContext
    {
        /** Entities which were created during deserialization. */
        [NotNull]
        private readonly IEntitiesProvider entitiesProvider;
        private readonly Dictionary<Guid, PersistedEntity> persistedEntities = new Dictionary<Guid, PersistedEntity>();
        /** Entities which were created, but weren't initialized. */

        private readonly Dictionary<Guid, PersistedEntity> uninitializedEntities = new Dictionary<Guid, PersistedEntity>();

        public UpdateDeserializationContext([NotNull] IEntitiesProvider entitiesProvider)
        {
            if (entitiesProvider == null)
                throw new ArgumentNullException("entitiesProvider");

            this.entitiesProvider = entitiesProvider;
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

            return entitiesProvider.TryGet(id) ?? CreatePersistedEntity(id, type);
        }

        public override void OnDeserialized([NotNull] PersistedEntity entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            uninitializedEntities.Remove(entity.Id);
        }

        [CanBeNull]
        public PersistedEntity TryGetById(Guid id)
        {
            PersistedEntity result;
            if (persistedEntities.TryGetValue(id, out result))
                return result;

            return entitiesProvider.TryGet(id);
        }
    }
}