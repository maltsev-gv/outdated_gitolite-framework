using System;
using JetBrains.Annotations;
using Resto.Framework.Data;

namespace Resto.Framework.Common.XmlSerialization.DeserializationContexts
{
    public interface IDeserializationContext
    {
        PersistedEntity CreatePersistedEntity(Guid id, [NotNull] Type type);

        PersistedEntity GetPersistedEntity(Guid id, [NotNull] Type type);

        void OnDeserialized([NotNull] PersistedEntity entity);

        bool ContainsChildEntity(Guid entityId);

        Entity GetChildEntity(Guid entityId);

        void SetChildEntity(Guid entityId, Entity entity);

        void ClearChildEntities();

        [CanBeNull]
        T TryGetPersistedEntity<T>(Guid id) where T : PersistedEntity;

        [NotNull]
        T GetPersistedEntity<T>(Guid id) where T : PersistedEntity;
    }
}