using System;
using Resto.Framework.Common;
using Resto.Framework.Xml;

namespace Resto.Framework.Data
{
    public class Entity : IEntity
    {
        private Guid id;

        public Guid Id
        {
            get { return id; }
            set { id = value; }
        }

        public Entity()
        {
            id = GuidGenerator.Next();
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
            var entity = obj as Entity;
            if (entity == null)
                return false;
            return id.Equals(entity.id);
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

    public static class EntityExtensions
    {
        public static Guid IdOrDefault(this IEntity entity)
        {
            return entity != null ? entity.Id : Guid.Empty;
        }
    }
}