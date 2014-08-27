using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using Resto.Framework.Data;

namespace Resto.Framework.Common.XmlSerialization.DeserializationContexts
{
    public sealed class StandAloneDeserializationContext : BaseDeserializationContext
    {
        private readonly Dictionary<Guid, PersistedEntity> persistedEntities = new Dictionary<Guid, PersistedEntity>();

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
            return result;
        }

        public override PersistedEntity GetPersistedEntity(Guid id, [NotNull] Type type)
        {
            if (type == null)
                throw new ArgumentNullException("type");
            if (type.IsInterface)
                throw new ArgumentException("Interfaces are not supported, use class type.");

            return CreatePersistedEntity(id, type);
        }

        public override void OnDeserialized(PersistedEntity entity)
        {}
    }
}