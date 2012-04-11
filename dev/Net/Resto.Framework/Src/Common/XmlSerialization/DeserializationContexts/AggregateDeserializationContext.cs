using System;
using JetBrains.Annotations;
using Resto.Framework.Data;

namespace Resto.Framework.Common.XmlSerialization.DeserializationContexts
{
    public sealed class AggregateDeserializationContext : BaseDeserializationContext
    {
        [NotNull]
        private readonly IDeserializationContext parent;

        public AggregateDeserializationContext([NotNull] IDeserializationContext parent)
        {
            if (parent == null)
                throw new ArgumentNullException("parent");

            this.parent = parent;
        }

        public override PersistedEntity CreatePersistedEntity(Guid id, [NotNull] Type type)
        {
            return parent.CreatePersistedEntity(id, type);
        }

        public override PersistedEntity GetPersistedEntity(Guid id, [NotNull] Type type)
        {
            return parent.GetPersistedEntity(id, type);
        }

        public override void OnDeserialized([NotNull] PersistedEntity entity)
        {
            parent.OnDeserialized(entity);
        }
    }
}