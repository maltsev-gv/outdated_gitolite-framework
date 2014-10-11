using System;
using JetBrains.Annotations;
using Resto.Framework.Data;

namespace Resto.Framework.Common.XmlSerialization.DeserializationContexts
{
    public interface IDeserializationContext
    {
        [NotNull]
        TRootEntityBaseType CreateRootEntity<TRootEntityBaseType>(Guid id, [NotNull] Type type) where TRootEntityBaseType : Entity, IRootEntity;

        [NotNull]
        TRootEntityBaseType GetRootEntity<TRootEntityBaseType>(Guid id, [NotNull] Type type) where TRootEntityBaseType : Entity, IRootEntity;

        void OnDeserialized([NotNull] IRootEntity entity);

        bool ContainsChildEntity(Guid entityId);

        Entity GetChildEntity(Guid entityId);

        void SetChildEntity(Guid entityId, Entity entity);

        void ClearChildEntities();
    }
}