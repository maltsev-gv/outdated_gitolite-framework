using System;
using System.Collections.Generic;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public sealed class WriteContext : IWriteContext
    {
        private readonly bool supportDifferentEntitiesWithEmptyId;
        private readonly HashSet<Guid> childEntities = new HashSet<Guid>();

        public WriteContext()
            : this (false)
        {}

        public WriteContext(bool supportDifferentEntitiesWithEmptyId)
        {
            this.supportDifferentEntitiesWithEmptyId = supportDifferentEntitiesWithEmptyId;
        }

        public bool IsChildEntityRegistered(Guid entityId)
        {
            if (supportDifferentEntitiesWithEmptyId && entityId == Guid.Empty)
                return false;

            return childEntities.Contains(entityId);
        }

        public void RegisterChildEntity(Guid entityId)
        {
            if (supportDifferentEntitiesWithEmptyId && entityId == Guid.Empty)
                return;

            childEntities.Add(entityId);
        }

        public IWriteContext CreateNew()
        {
            return new WriteContext(supportDifferentEntitiesWithEmptyId);
        }
    }
}