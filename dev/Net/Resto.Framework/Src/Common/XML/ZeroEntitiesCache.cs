using Resto.Framework.Data;

namespace Resto.Framework.Xml
{
    class ZeroEntitiesCache : SimpleEntitiesCache
    {
        public ZeroEntitiesCache(BaseEntityManager em)
            : base(em)
        {
        }

        public override bool SaveZeroChildEntities
        {
            get { return true; }
        }
    }
}
