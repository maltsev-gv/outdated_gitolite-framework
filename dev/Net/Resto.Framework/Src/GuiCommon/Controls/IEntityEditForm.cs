namespace Resto.Framework.UI.Common
{
    public interface IEntityEditFactory<T> //where T:PersistedEntity
    {
        /// <summary>
        /// Создание нового объекта
        /// Показать модальный диалог, и вернуть новый объект если нажали ок, или вернуть null
        /// </summary>
        /// <param name="name">Имя нового объекта </param>
        T MakeNewEntity(string name);
        /// <summary>
        /// Показать форму редоктирования уже существующего объекта
        /// </summary>
        /// <param name="entity">Существующий объект</param>
        void ShowEntityEditor(T entity);
    }

    public interface IEntityEditFactoryNoGen
    {
        /// <summary>
        /// Создание нового объекта
        /// Показать модальный диалог, и вернуть новый объект если нажали ок, или вернуть null
        /// </summary>
        /// <param name="name">Имя нового объекта </param>
        object MakeNewEntity(string name);
        /// <summary>
        /// Показать форму редактирования уже существующего объекта
        /// </summary>
        /// <param name="entity">Существующий объект</param>
        void ShowEntityEditor(object entity);
        //void AddEntityToList(RestoBox box,object DataSource, PersistedEntity entity);
    }

    public class IEntityEditFactoryNoGenImpl<T> : IEntityEditFactoryNoGen //where T : PersistedEntity
    {
        private readonly IEntityEditFactory<T> impl;

        public IEntityEditFactoryNoGenImpl(IEntityEditFactory<T> impl)
        {
            this.impl = impl;
        }
        /// <summary>
        /// Создание нового объекта
        /// Показать модальный диалог, и вернуть новый объект если нажали ок, или вернуть null
        /// </summary>
        /// <param name="name">Имя нового объекта </param>
        public object MakeNewEntity(string name)
        {
            return impl.MakeNewEntity(name);
        }
        /// <summary>
        /// Показать форму редактирования уже существующего объекта
        /// </summary>
        /// <param name="entity">Существующий объект</param>
        public void ShowEntityEditor(object entity)
        {
            impl.ShowEntityEditor((T)entity);
        }
    }
    
}
