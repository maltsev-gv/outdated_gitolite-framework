using System;
using Resto.Framework.Data;
using Resto.Framework.Xml;

namespace Resto.Framework.Src.Common.XML
{
    [Obsolete]
    public static class EntitiesCacheExtensions
    {
        public static T TryGetPersistedEntity<T>(this EntitiesCache cache, Guid id) where T : PersistedEntity
        {
            return id != Guid.Empty ? (T)cache.GetPersistedEntity(id, typeof(T)) : null;
        }

        public static T GetPersistedEntity<T>(this EntitiesCache cache, Guid id) where T : PersistedEntity
        {
            if (id == Guid.Empty)
                throw new ArgumentOutOfRangeException("id", id, "id cannot be Guid.Empty");

            return (T)cache.GetPersistedEntity(id, typeof(T));
        }
    }
}