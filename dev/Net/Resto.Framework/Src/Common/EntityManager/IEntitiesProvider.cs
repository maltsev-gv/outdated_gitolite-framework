using System;

using JetBrains.Annotations;

using Resto.Framework.Common;

namespace Resto.Framework.Data
{
    public interface IEntitiesProvider
    {
        /// <summary>
        /// Получить entity по <paramref name="id"/>.
        /// </summary>
        /// <param name="id">Entity id.</param>
        /// <returns>Entity с указанным id.</returns>
        /// <exception cref="RestoException">
        /// Entity с id <paramref name="id"/> нет.
        /// </exception>
        [NotNull]
        PersistedEntity Get(Guid id);

        /// <summary>
        /// Получить entity по <paramref name="id"/>.
        /// </summary>
        /// <param name="id">Entity id.</param>
        /// <returns>Entity с указанным id или <c>null</c>.</returns>
        [CanBeNull]
        PersistedEntity TryGet(Guid id);
    }
}