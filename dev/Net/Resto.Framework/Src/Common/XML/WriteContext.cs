using System;
using System.Collections.Generic;
using Resto.Framework.Data;

namespace Resto.Framework.Xml
{
    public class WriteContext
    {
        private readonly Dictionary<Guid, Entity> childEntities = new Dictionary<Guid, Entity>();

        public Dictionary<Guid, Entity> ChildEntities
        {
            get { return childEntities; }
        }

        public virtual bool SaveZeroChildEntities
        {
            get { return false; }
        }

        public bool FancyFormat { get; set; }

        public virtual WriteContext CreateNew()
        {
            return new WriteContext();
        }
    }

}