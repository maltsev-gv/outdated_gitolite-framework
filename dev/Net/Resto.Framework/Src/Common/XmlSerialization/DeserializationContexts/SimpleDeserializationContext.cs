using System;
using JetBrains.Annotations;
using Resto.Framework.Data;

namespace Resto.Framework.Common.XmlSerialization.DeserializationContexts
{
    public sealed class SimpleDeserializationContext : BaseDeserializationContext
    {
        private readonly bool supportDifferentEntitiesWithEmptyId;
        [NotNull]
        private readonly IBaseEntityManager entityManager;

        public SimpleDeserializationContext([NotNull] IBaseEntityManager entityManager)
            : this(entityManager, false)
        {}

        public SimpleDeserializationContext([NotNull] IBaseEntityManager entityManager, bool supportDifferentEntitiesWithEmptyId)
        {
            if (entityManager == null)
                throw new ArgumentNullException("entityManager");

            this.entityManager = entityManager;
            this.supportDifferentEntitiesWithEmptyId = supportDifferentEntitiesWithEmptyId;
        }

        public override PersistedEntity CreatePersistedEntity(Guid id, [NotNull] Type type)
        {
            throw new NotSupportedException();
        }

        public override PersistedEntity GetPersistedEntity(Guid id, [NotNull] Type type)
        {
            return entityManager.Get(id);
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