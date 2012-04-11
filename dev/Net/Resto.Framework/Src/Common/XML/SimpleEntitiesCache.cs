using System;
using Resto.Framework.Data;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public sealed class SimpleEntitiesCache : EntitiesCache
    {
        private readonly bool supportDifferentEntitiesWithEmptyId;
        private readonly IBaseEntityManager em;

        public SimpleEntitiesCache(IBaseEntityManager em)
            : this(em, false)
        {
            this.em = em;
        }

        public SimpleEntitiesCache(IBaseEntityManager em, bool supportDifferentEntitiesWithEmptyId)
        {
            this.em = em;
            this.supportDifferentEntitiesWithEmptyId = supportDifferentEntitiesWithEmptyId;
        }

        public override PersistedEntity CreatePersistedEntity(Guid id, Type type)
        {
            throw new NotSupportedException();
        }

        public override PersistedEntity GetPersistedEntity(Guid id, Type type)
        {
            return em.Get(id);
        }

        public override void SetChildEntity(Guid entityId, Entity entity)
        {
            if (supportDifferentEntitiesWithEmptyId && entityId == Guid.Empty)
                return;

            base.SetChildEntity(entityId, entity);
        }

        public override void OnDeserialized(PersistedEntity entity)
        {
            throw new NotSupportedException();
        }
    }
}