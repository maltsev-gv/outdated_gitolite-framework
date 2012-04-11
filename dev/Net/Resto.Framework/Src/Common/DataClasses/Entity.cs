using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Resto.Framework.Common;
using Resto.Framework.Common.XmlSerialization;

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
            var newEntity = Serializer.DeepClone(this);
            newEntity.id = newId;
            return newEntity;
        }
    }

    public static class EntityExtensions
    {
        public static Guid IdOrDefault([CanBeNull] this IEntity entity)
        {
            return entity != null ? entity.Id : Guid.Empty;
        }
    }

    public static class EntityEqualityComparer<T> where T : IEntity
    {
        public static readonly EqualityComparer<T> Default = new EntityEqualityComparerPrivate();

        private sealed class EntityEqualityComparerPrivate : EqualityComparer<T>
        {
            public override bool Equals(T x, T y)
            {
                if (object.Equals(x, default(T)))
                    return object.Equals(y, default(T));

                return !object.Equals(y, default(T)) && x.Id == y.Id;
            }

            public override int GetHashCode(T obj)
            {
                return object.Equals(obj, default(T)) ? 0 : obj.Id.GetHashCode();
            }
        }
    }
}