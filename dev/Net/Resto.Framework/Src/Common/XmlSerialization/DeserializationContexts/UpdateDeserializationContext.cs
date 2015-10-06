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
        private readonly Dictionary<Guid, Entity> rootEntities = new Dictionary<Guid, Entity>(GuidComparer.Default);
        /** Entities which were created, but weren't initialized. */

        private readonly Dictionary<Guid, Entity> uninitializedEntities = new Dictionary<Guid, Entity>(GuidComparer.Default);

        public UpdateDeserializationContext([NotNull] IEntitiesProvider entitiesProvider)
        {
            if (entitiesProvider == null)
                throw new ArgumentNullException("entitiesProvider");

            this.entitiesProvider = entitiesProvider;
        }

        [NotNull]
        public IEnumerable<Entity> UninitializedEntities
        {
            get { return uninitializedEntities.Values; }
        }

        public override TRootEntityBaseType CreateRootEntity<TRootEntityBaseType>(Guid id, Type type)
        {
            if (type == null)
                throw new ArgumentNullException("type");

            Entity existingEntity;
            if (rootEntities.TryGetValue(id, out existingEntity))
                return (TRootEntityBaseType)existingEntity;

            var result = Serializer.CreateRootEntity<TRootEntityBaseType>(type);
            result.Id = id;
            rootEntities[id] = result;
            uninitializedEntities[id] = result;
            return result;
        }

        public override TRootEntityBaseType GetRootEntity<TRootEntityBaseType>(Guid id, Type type)
        {
            if (type == null)
                throw new ArgumentNullException("type");
            if (type.IsInterface)
                throw new ArgumentException("Interfaces are not supported, use class type.");

            return entitiesProvider.GetEntities<TRootEntityBaseType>().TryGet(id) ?? CreateRootEntity<TRootEntityBaseType>(id, type);
        }

        public override void OnDeserialized([NotNull] IRootEntity entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            uninitializedEntities.Remove(entity.Id);
        }

        [CanBeNull]
        public TRootEntityBaseType TryGetById<TRootEntityBaseType>(Guid id) where TRootEntityBaseType : Entity, IRootEntity
        {
            Entity existingEntity;
            if (rootEntities.TryGetValue(id, out existingEntity))
                return (TRootEntityBaseType)existingEntity;

            return entitiesProvider.GetEntities<TRootEntityBaseType>().TryGet(id);
        }
    }
}