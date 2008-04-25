using System;
using Resto.Framework.Xml;

namespace Resto.Framework.Data
{
    public class Entity
    {
        private Guid id;

        public Guid Id
        {
            get { return id; }
            protected set { id = value; }
        }

        public Entity()
        {
        }

        public Entity(Guid id)
        {
            this.id = id;
        }

        public override string ToString()
        {
            return GetType().Name + "[" + Id + "]";
        }

        public Entity DeepClone(Guid newId)
        {
            Entity newEntity = XMLConverter.DeepClone(this);
            newEntity.id = newId;
            return newEntity;
        }
    }

}