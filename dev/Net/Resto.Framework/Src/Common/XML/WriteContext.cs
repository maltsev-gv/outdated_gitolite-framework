using System;
using System.Collections.Generic;
using Resto.Framework.Data;

namespace Resto.Framework.Xml
{
    public class WriteContext
    {
        private readonly Dictionary<Guid, Entity> childEntities = new Dictionary<Guid, Entity>();

        public virtual bool ContainsChildEntity(Guid entityId)
        {
            return childEntities.ContainsKey(entityId);
        }

        public virtual void SetChildEntity(Guid entityId, Entity entity)
        {
            childEntities[entityId] = entity;
        }

        public virtual bool SaveZeroChildEntities
        {
            get { return false; }
        }

        public bool FancyFormat { get; set; }

        public bool OmitXmlDeclaration { get; set; }

        public virtual WriteContext CreateNew()
        {
            return new WriteContext();
        }
    }

}