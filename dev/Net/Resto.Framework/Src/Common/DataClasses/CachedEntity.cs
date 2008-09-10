using System;

namespace Resto.Framework.Data
{
    [DataClass("CachedEntity")]
    public partial class CachedEntity : Entity
    {
        [HasDefaultValue]
        private int revision = 0;
        [HasDefaultValue]
        private Guid lastModifyNode;

        public CachedEntity() { }

        public CachedEntity(Guid id)
            : base(id)
        {
        }

        public int Revision
        {
            get { return revision; }
            set { revision = value; }
        }

    }
}
