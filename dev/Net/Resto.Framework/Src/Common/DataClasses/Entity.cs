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
            set { id = value; }
        }

        public Entity()
        {
        }

        public Entity(Guid id)
        {
            this.id = id;
        }

        public override int GetHashCode()
        {
            return id.GetHashCode();
        }

        public override bool Equals(object obj)
        {
            if (!(obj is Entity))
                return false;
            return id.Equals(((Entity)obj).id);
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