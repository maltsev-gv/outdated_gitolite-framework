using Resto.Framework.Data;

namespace Resto.Framework.Xml
{
    internal sealed class ZeroEntitiesCache : SimpleEntitiesCache
    {
        public ZeroEntitiesCache(IBaseEntityManager em)
            : base(em)
        {}

        public override bool SaveZeroChildEntities
        {
            get { return true; }
        }
    }
}