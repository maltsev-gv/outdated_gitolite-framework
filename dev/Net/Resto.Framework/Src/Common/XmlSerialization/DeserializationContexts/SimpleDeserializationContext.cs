using System;
using JetBrains.Annotations;
using Resto.Framework.Data;

namespace Resto.Framework.Common.XmlSerialization.DeserializationContexts
{
    public sealed class SimpleDeserializationContext : BaseDeserializationContext
    {
        private readonly bool supportDifferentEntitiesWithEmptyId;
        [NotNull]
        private readonly IEntitiesProvider entitiesProvider;

        public SimpleDeserializationContext([NotNull] IEntitiesProvider entitiesProvider, bool supportDifferentEntitiesWithEmptyId = false)
        {
            if (entitiesProvider == null)
                throw new ArgumentNullException("entitiesProvider");

            this.entitiesProvider = entitiesProvider;
            this.supportDifferentEntitiesWithEmptyId = supportDifferentEntitiesWithEmptyId;
        }

        public override PersistedEntity CreatePersistedEntity(Guid id, [NotNull] Type type)
        {
            throw new NotSupportedException();
        }

        public override PersistedEntity GetPersistedEntity(Guid id, [NotNull] Type type)
        {
            return entitiesProvider.Get(id);
        }

        public override void SetChildEntity(Guid entityId, Entity entity)
        {
            if (supportDifferentEntitiesWithEmptyId && entityId == Guid.Empty)
                return;

            base.SetChildEntity(entityId, entity);
        }

        public override void OnDeserialized([NotNull] PersistedEntity entity)
        {
            throw new NotSupportedException();
        }
    }
}