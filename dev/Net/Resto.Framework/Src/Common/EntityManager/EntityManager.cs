using System;
using System.Diagnostics;

using JetBrains.Annotations;

namespace Resto.Framework.Data
{
    public static class EntityManager
    {
        [CanBeNull]
        private static IEntitiesProviderFactory entitiesProviderFactory;

        [CanBeNull]
        public static IEntitiesProviderFactory EntitiesProviderFactory
        {
            get { return entitiesProviderFactory; }
            set { entitiesProviderFactory = value; }
        }

        [CanBeNull]
        private static IEntitiesProvider entitiesProvider;
        [CanBeNull]
        private static IBaseEntityManager entityManager;

        public static void ResetInstance()
        {
            if (entitiesProviderFactory == null)
                throw new InvalidOperationException("Entity provider factory has not been setted.");

            entitiesProvider = entitiesProviderFactory.Create();
            entityManager = entitiesProvider as IBaseEntityManager;
        }

        [NotNull]
        public static IEntitiesProvider EntitiesProvider
        {
            get
            {
                if (entitiesProvider == null)
                    ResetInstance();

                Debug.Assert(entitiesProvider != null);

                return entitiesProvider;
            }
        }

        [NotNull]
        public static IBaseEntityManager INSTANCE
        {
            get
            {
                if (entitiesProvider == null)
                    ResetInstance();

                if (entityManager == null)
                    throw new InvalidOperationException("Entity provider does not implement IBaseEntityManager interface.");

                return entityManager;
            }
        }
    }
}