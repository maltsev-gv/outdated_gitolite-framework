using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Resto.Framework.Data;

namespace Resto.Framework.Common.XmlSerialization.DeserializationContexts
{
    public abstract class BaseDeserializationContext : IDeserializationContext
    {
        private readonly Dictionary<Guid, Entity> childEntities = new Dictionary<Guid, Entity>();

        public abstract PersistedEntity CreatePersistedEntity(Guid id, [NotNull] Type type);

        public abstract PersistedEntity GetPersistedEntity(Guid id, [NotNull] Type type);

        public abstract void OnDeserialized([NotNull] PersistedEntity entity);

        public virtual bool ContainsChildEntity(Guid entityId)
        {
            return childEntities.ContainsKey(entityId);
        }

        public virtual Entity GetChildEntity(Guid entityId)
        {
            return childEntities[entityId];
        }

        public virtual void SetChildEntity(Guid entityId, Entity entity)
        {
            childEntities[entityId] = entity;
        }

        public void ClearChildEntities()
        {
            childEntities.Clear();
        }

        public T TryGetPersistedEntity<T>(Guid id) where T : PersistedEntity
        {
            return id != Guid.Empty ? (T)GetPersistedEntity(id, typeof(T)) : null;
        }

        public T GetPersistedEntity<T>(Guid id) where T : PersistedEntity
        {
            if (id == Guid.Empty)
                throw new ArgumentOutOfRangeException("id", id, "id cannot be Guid.Empty");

            return (T)GetPersistedEntity(id, typeof(T));
        }
    }
}