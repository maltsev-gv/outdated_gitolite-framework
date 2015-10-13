using System;
using System.Collections.Generic;

using Resto.Framework.Data;

namespace Resto.Framework.Common.XmlSerialization.DeserializationContexts
{
    public sealed class StandaloneDeserializationContext : BaseDeserializationContext
    {
        private readonly Dictionary<Guid, Entity> rootEntities = new Dictionary<Guid, Entity>(GuidComparer.Default);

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
            return result;
        }

        public override TRootEntityBaseType GetRootEntity<TRootEntityBaseType>(Guid id, Type type)
        {
            if (type == null)
                throw new ArgumentNullException("type");
            if (type.IsInterface)
                throw new ArgumentException("Interfaces are not supported, use class type.");

            return CreateRootEntity<TRootEntityBaseType>(id, type);
        }

        public override void OnDeserialized(IRootEntity entity)
        {}
    }
}