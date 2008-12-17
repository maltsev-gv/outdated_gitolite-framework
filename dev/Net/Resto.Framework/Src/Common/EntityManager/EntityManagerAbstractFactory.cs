namespace Resto.Framework.Data
{
    public abstract class EntityManagerAbstractFactory
    {
        public abstract IBaseEntityManager CreateInstance();
    }
}