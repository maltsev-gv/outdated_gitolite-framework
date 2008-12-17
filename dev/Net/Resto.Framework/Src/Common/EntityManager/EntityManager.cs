using Resto.Framework.Common;

namespace Resto.Framework.Data
{
    public static class EntityManager
    {
        private static IBaseEntityManager instance;

        private static EntityManagerAbstractFactory entityManagerFactory;
        public static EntityManagerAbstractFactory EntityManagerFactory
        {
            get
            {
                if (entityManagerFactory == null)
                    throw new RestoException("EntityManagerFactory is null");
                return entityManagerFactory;
            }
            set
            {
                entityManagerFactory = value;
            }
        }


        public static void ResetInstance()
        {
            instance = EntityManagerFactory.CreateInstance();
        }

        public static IBaseEntityManager INSTANCE
        {
            get
            {
                if (instance == null)
                {
                    ResetInstance();
                }
                return instance;
            }
        }

    }

}