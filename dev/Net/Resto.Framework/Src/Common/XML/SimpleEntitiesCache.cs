using System;
using Resto.Framework.Data;

namespace Resto.Framework.Xml
{
    public class SimpleEntitiesCache : EntitiesCache
    {
        private readonly IBaseEntityManager em;

        public SimpleEntitiesCache(IBaseEntityManager em)
        {
            this.em = em;
        }

        public override PersistedEntity CreatePersistedEntity(Guid id, Type type)
        {
            throw new NotImplementedException();
        }

        public override PersistedEntity GetPersistedEntity(Guid id, Type type)
        {
            return em.Get(id);
        }

        public override void OnDeserialized(PersistedEntity entity)
        {
            throw new NotImplementedException();
        }
    }

}