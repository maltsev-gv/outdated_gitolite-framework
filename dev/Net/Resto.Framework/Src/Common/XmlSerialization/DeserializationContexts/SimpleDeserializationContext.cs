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

        public override TRootEntityBaseType CreateRootEntity<TRootEntityBaseType>(Guid id, Type type)
        {
            throw new NotSupportedException();
        }

        public override TRootEntityBaseType GetRootEntity<TRootEntityBaseType>(Guid id, Type type)
        {
            return entitiesProvider.GetEntities<TRootEntityBaseType>().Get(id);
        }

        public override void SetChildEntity(Guid entityId, Entity entity)
        {
            if (supportDifferentEntitiesWithEmptyId && entityId == Guid.Empty)
                return;

            base.SetChildEntity(entityId, entity);
        }

        public override void OnDeserialized([NotNull] IRootEntity entity)
        {
            throw new NotSupportedException();
        }
    }
}