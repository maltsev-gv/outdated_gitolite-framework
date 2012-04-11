using System;
using Resto.Framework.Data;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public sealed class AggregateEntitiesCache : EntitiesCache
    {
        private readonly EntitiesCache parent;

        public AggregateEntitiesCache(EntitiesCache parent)
        {
            this.parent = parent;
        }

        public override PersistedEntity CreatePersistedEntity(Guid id, Type type)
        {
            return parent.CreatePersistedEntity(id, type);
        }

        public override PersistedEntity GetPersistedEntity(Guid id, Type type)
        {
            return parent.GetPersistedEntity(id, type);
        }

        public override void OnDeserialized(PersistedEntity entity)
        {
            parent.OnDeserialized(entity);
        }
    }
}