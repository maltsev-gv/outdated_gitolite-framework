using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using JetBrains.Annotations;
using log4net;
using Resto.Framework.Common;
using Resto.Framework.Xml;

namespace Resto.Framework.Data
{
    public interface IBaseEntityManager
    {
        /// <summary>
        /// Путь до файла, где хранится кэш Persisted entities
        /// </summary>
        string CacheFilePath { get; }
        /// <summary>
        /// Текущая версия PE
        /// </summary>
        int EntitiesUpdateRevision { get; }
        /// <summary>
        /// Очищает EM, выставляет ревизию в -1
        /// </summary>
        void Reset();
        /// <summary>
        /// Сохраняте PE в кэш
        /// </summary>
        void SaveEntities();
        /// <summary>
        /// Загружает PE из кэша
        /// </summary>
        /// <returns>Весь кэш PE одним объектом</returns>
        [CanBeNull]
        ParsedEntitiesUpdate LoadEntites();
        /// <summary>
        /// Разбирает оновление пришедшее с сервера
        /// </summary>
        /// <param name="update">Апдейт</param>
        /// <returns>Разобранные PE</returns>
        [CanBeNull]
        ParsedEntitiesUpdate ParseUpdate(EntitiesUpdate update);
        /// <summary>
        /// Обработка разробранного обновление пришедшего с сервера или загруженного из кэша
        /// </summary>
        /// <param name="update">Разобранный апдейт</param>
        /// <returns>Успешно ли был обработан апдейт</returns>
        bool OnDataUpdate(ParsedEntitiesUpdate update);
        /// <summary>
        /// Содержет ли EM PE c таким id
        /// </summary>
        /// <param name="id">GUID PE</param>
        /// <returns></returns>
        bool Contains(Guid id);
        /// <summary>
        /// Содержет ли EM PE c таким id типа T
        /// </summary>
        /// <typeparam name="T">Тип PE</typeparam>
        /// <param name="id">GUID PE</param>
        /// <returns></returns>
        bool Contains<T>(Guid id) where T : PersistedEntity;
        /// <summary>
        /// Содежит ли PE этот объект
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        bool Contains(PersistedEntity entity);
        /// <summary>
        /// Получение не типизированного объекта из EM
        /// </summary>
        /// <param name="id"></param>
        /// <exception cref="KeyNotFoundException">Если был передан Id объекта, который отсутствует в кэше</exception>
        /// <returns></returns>
        [NotNull]
        PersistedEntity Get(Guid id);
        /// <summary>
        /// Получение объекта из EM по идентификатору и типу
        /// </summary>
        /// <exception cref="KeyNotFoundException">Если был передан Id объекта, который отсутствует в кэше</exception>
        /// <typeparam name="T">Тип PE</typeparam>
        /// <param name="id"></param>
        /// <returns></returns>
        T Get<T>(Guid id) where T : PersistedEntity;
        FixedList<TEntity> GetAll<TEntity>() where TEntity : PersistedEntity;
        FixedList<TEntity> GetAllNotDeleted<TEntity>() where TEntity : PersistedEntity;
        FixedList<TEntity> GetAll<TEntity>(Func<TEntity, bool> filter) where TEntity : PersistedEntity;
        FixedList<TEntity> GetAllNotDeleted<TEntity>(Func<TEntity, bool> filter) where TEntity : PersistedEntity;
        [CanBeNull]
        TEntity GetSingleton<TEntity>() where TEntity : PersistedEntity;
        [CanBeNull]
        TEntity GetSingleton<TEntity>(bool raiseExceptionOnIncorrectState) where TEntity : PersistedEntity;
        TEntity CreateDetachedCopy<TEntity>(TEntity mainEntity) where TEntity : PersistedEntity;
        TEntity Merge<TEntity>(TEntity entity) where TEntity : PersistedEntity;
        void CallEntityEvent(PersistedEntity entity, EntityEventType eventType);

        /// <summary>
        /// Добавление подписки на события изменения всех объектов типа PersistedEntity
        /// </summary>
        /// <param name="type"></param>
        /// <param name="listener"></param>
        void AddListener(Type type, EntityEventListener listener);

        /// <summary>
        /// Удаление подписки на события изменения всех объектов типа PersistedEntity
        /// </summary>
        /// <param name="type"></param>
        /// <param name="listener"></param>
        void RemoveListener(Type type, EntityEventListener listener);

        /// <summary>
        /// Добавление подписки на события изменения всех объектов типа
        /// </summary>
        /// <typeparam name="T">Тип объектов</typeparam>
        /// <param name="listener"></param>
        void AddListener<T>(EntityEventListener<T> listener) where T : PersistedEntity;
        /// <summary>
        /// Удаление подписки на события изменения всех объектов типа
        /// </summary>
        /// <typeparam name="T">Тип объектов</typeparam>
        /// <param name="listener"></param>
        void RemoveListener<T>(EntityEventListener<T> listener) where T : PersistedEntity;
    }

    public abstract class BaseEntityManager : IBaseEntityManager
    {
        protected static readonly ILog Log = LogFactory.Instance.GetLogger(typeof(BaseEntityManager));

        #region Data Members

        //protected readonly object updatingLock = new object();
        protected readonly ReaderWriterLockSlim accessLock = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);

        protected int entitiesUpdateRevision = -1;
        protected Guid? serverInstanceId;

        protected readonly Dictionary<Guid, PersistedEntity> entities = new Dictionary<Guid, PersistedEntity>();
        protected readonly Dictionary<Type, Set<IEntityEventListenersNoGen>> listenersByType = new Dictionary<Type, Set<IEntityEventListenersNoGen>>();
        protected readonly Dictionary<Type, EntityList<PersistedEntity>> entitiesByType = new Dictionary<Type, EntityList<PersistedEntity>>();

        private static readonly Dictionary<Type, Type> rootTypes = new Dictionary<Type, Type>();

        #endregion Data Members

        #region Properties

        public virtual string CacheFilePath
        {
            get { return String.Empty; }
        }

        #endregion Properties

        #region Methods

        public void Reset()
        {
            accessLock.EnterWriteLock();
            try
            {
                entities.Clear();
                entitiesByType.Clear();

                ResetInternal();
            }
            finally
            {
                accessLock.ExitWriteLock();
            }
        }

        public int EntitiesUpdateRevision
        {
            get { return entitiesUpdateRevision; }
        }

        public virtual void SaveEntities()
        {
        }

        public virtual ParsedEntitiesUpdate LoadEntites()
        {
            return null;
        }

        public virtual ParsedEntitiesUpdate ParseUpdate(EntitiesUpdate update)
        {
            return null;
        }

        public abstract bool OnDataUpdate(ParsedEntitiesUpdate update);

        #endregion Methods

        #region Implementation

        protected virtual void ResetInternal()
        {
            entitiesUpdateRevision = -1;
            serverInstanceId = null;
        }

        #endregion Implementation

        #region Entities

        /// <summary>
        /// Приходит ли entity в апдейтах с сервера или создается локально
        /// </summary>
        /// <param name="entity">Entity</param>
        /// <returns>true - entity приходит в апдейтах с сервера / 
        /// false - entity не приходит в апдейтах с сервера (создается локально)</returns>
        protected virtual bool IsServerSideEntity(Entity entity)
        {
            return true;
        }

        public virtual bool Contains(Guid id)
        {
            accessLock.EnterReadLock();
            try
            {
                return entities.ContainsKey(id);
            }
            finally
            {
                accessLock.ExitReadLock();
            }
        }

        public virtual bool Contains<T>(Guid id) where T : PersistedEntity
        {
            accessLock.EnterReadLock();
            try
            {
                PersistedEntity entity;
                if (!entities.TryGetValue(id, out entity))
                {
                    return false;
                }
                return entity is T;
            }
            finally
            {
                accessLock.ExitReadLock();
            }
        }

        public virtual bool Contains(PersistedEntity entity)
        {
            accessLock.EnterReadLock();
            try
            {
                PersistedEntity existingEntity;
                if (!entities.TryGetValue(entity.Id, out existingEntity))
                {
                    return false;
                }
                return existingEntity == entity;
            }
            finally
            {
                accessLock.ExitReadLock();
            }
        }

        [NotNull]
        public virtual PersistedEntity Get(Guid id)
        {
            accessLock.EnterReadLock();
            try
            {
                PersistedEntity entity;
                if (!entities.TryGetValue(id, out entity))
                {
                    throw new RestoException("Entity with given id was not found: " + id);
                }
                return entity;
            }
            finally
            {
                accessLock.ExitReadLock();
            }
        }

        public virtual T Get<T>(Guid id) where T : PersistedEntity
        {
            accessLock.EnterReadLock();
            try
            {
                return (T)entities[id];
            }
            catch (Exception ex)
            {
                Log.Error(
                    string.Format("Can't find entitiy of type {0}, id: {1}", typeof(T), id), ex);
                throw;
            }
            finally
            {
                accessLock.ExitReadLock();
            }
        }

        public static Type GetRootType(Type entityType)
        {
            Type rootType;
            if (rootTypes.TryGetValue(entityType, out rootType))
            {
                return rootType;
            }
            rootType = entityType;
            while (rootType != null)
            {
                if (rootType.IsDefined(typeof(RootEntity), false))
                {
                    rootTypes[entityType] = rootType;
                    return rootType;
                }
                rootType = rootType.BaseType;
            }
            throw new RestoException("Class and its superclasses are not annotated with [RootEntity]: " + entityType);
        }

        protected void Add([NotNull] PersistedEntity entity)
        {
            accessLock.EnterWriteLock();
            try
            {
                if (entities.ContainsKey(entity.Id))
                {
                    throw new RestoException("Entity with same id already exists: " + entity.Id);
                }

                Type type = GetRootType(entity.GetType());

                EntityList<PersistedEntity> list;
                if (!entitiesByType.TryGetValue(type, out list))
                {
                    list = new EntityList<PersistedEntity>();
                    entitiesByType[type] = list;
                }

                list.Add(entity);

                entities[entity.Id] = entity;
            }
            finally
            {
                accessLock.ExitWriteLock();
            }
        }

        public virtual FixedList<TEntity> GetAll<TEntity>() where TEntity : PersistedEntity
        {
            return GetAll<TEntity>(false, null);
        }

        public virtual FixedList<TEntity> GetAllNotDeleted<TEntity>() where TEntity : PersistedEntity
        {
            return GetAll<TEntity>(true, null);
        }

        public virtual FixedList<TEntity> GetAll<TEntity>(Func<TEntity, bool> filter) where TEntity : PersistedEntity
        {
            return GetAll(false, filter);
        }

        public virtual FixedList<TEntity> GetAllNotDeleted<TEntity>(Func<TEntity, bool> filter) where TEntity : PersistedEntity
        {
            return GetAll(true, filter);
        }

        private FixedList<TEntity> GetAll<TEntity>(bool notDeleted, Func<TEntity, bool> filter) where TEntity : PersistedEntity
        {
            accessLock.EnterReadLock();
            try
            {
                Type entityType = typeof(TEntity);
                Type rootType = GetRootType(entityType);
                if (!entitiesByType.ContainsKey(rootType)) return FixedList<TEntity>.Empty();

                var entitiesForSearch = (entityType == rootType)
                                        ? entitiesByType[rootType]
                                        : entitiesByType[rootType].Where(e => e is TEntity);

                var result = entitiesForSearch
                    .Where(e => !notDeleted || !e.Deleted)
                    .Where(e => filter == null || filter((TEntity)e))
                    .Cast<TEntity>()
                    .ToList();

                return new FixedList<TEntity>(result);

            }
            finally
            {
                accessLock.ExitReadLock();
            }
        }

        public TEntity GetSingleton<TEntity>() where TEntity : PersistedEntity
        {
            return GetSingleton<TEntity>(false);
        }

        public TEntity GetSingleton<TEntity>(bool raiseExceptionOnIncorrectState) where TEntity : PersistedEntity
        {
            accessLock.EnterReadLock();
            try
            {
                IList<TEntity> list = GetAll<TEntity>();
                if (list.Count == 0) return null;
                if ((raiseExceptionOnIncorrectState) && (list.Count > 1))
                {
                    string errorStr = String.Format(
                        "Too many instances of '{0}': {1}. Must be only one.",
                        typeof(TEntity).Name, list.Count);
                    Log.Error(errorStr);
                    throw new RestoException(errorStr);
                }
                return list[0];
            }
            finally
            {
                accessLock.ExitReadLock();
            }
        }

        protected virtual void RemoveInternal(PersistedEntity entity)
        {
        }

        protected void Remove(PersistedEntity entity)
        {
            accessLock.EnterWriteLock();
            try
            {
                if (!entities.ContainsKey(entity.Id))
                {
                    throw new RestoException("Entity with give id does not exists: " + entity.Id);
                }

                EntityList<PersistedEntity> list = entitiesByType[GetRootType(entity.GetType())];
                list.Remove(entity);
                entities.Remove(entity.Id);
                RemoveInternal(entity);
            }
            finally
            {
                accessLock.ExitWriteLock();
            }
        }

        public TEntity CreateDetachedCopy<TEntity>(TEntity mainEntity) where TEntity : PersistedEntity
        {
            return XMLConverter.DeepClone(mainEntity);
        }

        public TEntity Merge<TEntity>(TEntity entity) where TEntity : PersistedEntity
        {
            if (Contains(entity.Id))
            {
                TEntity mainEntity = (TEntity)Get(entity.Id);
                if (mainEntity == entity)
                {
                    throw new RestoException("Merge can be called on copied entities only");
                }
                XMLConverter.ShallowCopy(entity, mainEntity);
                return mainEntity;
            }
            else
            {
                TEntity mainEntity = XMLConverter.DeepClone(entity);
                return mainEntity;
            }
        }

        protected bool ProcessUpdateInternal(ParsedEntitiesUpdate update)
        {
            if (update.Revision == entitiesUpdateRevision && update.Items.Count == 0)
            {
                //Если не изменилась ни ревизия, ни один объект, то это пустой update, просто выходим
                return true;
            }

            if (update.Revision <= entitiesUpdateRevision && update.ServerInstanceId == serverInstanceId)
            {
                Log.Info("Obsolete server update revision " + update.Revision + ". Local timestamp: " + entitiesUpdateRevision);
                return false;
            }


            // помещать события об изменении объектов будем в список - добавление в него быстрей, чем в коллекцию
            List<KeyValuePair<PersistedEntity, EntityEventType>> entityEvents;

            accessLock.EnterWriteLock();
            try
            {
                entityEvents = new List<KeyValuePair<PersistedEntity, EntityEventType>>(update.Items.Count);

                int updateCounter = 0;
                int createCounter = 0;
                int deleteCounter = 0;

                foreach (ParsedEntitiesUpdateItem item in update.Items)
                {
                    if (Contains(item.Id))
                    {
                        PersistedEntity oldValue = Get(item.Id);
                        if (item.Deleted)
                        {
                            Remove(oldValue);
                            entityEvents.Add(new KeyValuePair<PersistedEntity, EntityEventType>(oldValue, EntityEventType.REMOVED));
                            deleteCounter++;
//                            if (update.Items.Count < 10)
//                                Log.DebugFormat("Deleted entity type - {0}", oldValue.GetType().FullName);
                        }
                        else
                        {
                            XMLConverter.ShallowCopy(item.Entity, oldValue);
                            entityEvents.Add(new KeyValuePair<PersistedEntity, EntityEventType>(oldValue, EntityEventType.UPDATED));
                            updateCounter++;
//                            if (update.Items.Count < 10)
//                                Log.DebugFormat("Updated entity type - {0}", oldValue.GetType().FullName);
                        }
                    }
                    else if (!item.Deleted)
                    {
                        Add(item.Entity);
                        entityEvents.Add(new KeyValuePair<PersistedEntity, EntityEventType>(item.Entity, EntityEventType.CREATED));
                        createCounter++;
//                        if (update.Items.Count < 10)
//                            Log.DebugFormat("Created entity type - {0}", item.Entity.GetType().FullName);
                    }
                }

                if (update.FullUpdate)
                {
                    // не создаем вспомогательных списков для вычисления разницы между сущесвующими и пришедшими объектами,
                    // т.к. это чревато большим overhead'ом по памяти
                    foreach (Guid id in entities.Keys.Except(update.Items.Select(entity => entity.Id)))
                    {
                        PersistedEntity entity = Get(id);
                        // удаляем только Entity, которые присылаются с сервера
                        if (IsServerSideEntity(entity))
                        {
                            Remove(entity);
                            entityEvents.Add(new KeyValuePair<PersistedEntity, EntityEventType>(entity, EntityEventType.REMOVED));
                            deleteCounter++;
                        }
                    }
                }

                entitiesUpdateRevision = update.Revision;

                if (serverInstanceId != update.ServerInstanceId)
                {
                    /* TODO Кусок кода закоментирован, т.к. из-за него глючит номенклатура после перезагрузки сервера
                                        //Если изменился сервер ID, то сервер сменился и нужно на всякий случай запросить полный update
                                        if (serverInstanceId != null)
                                        {
                                            //Чтобы запросить полный update, ставим ревизию в -1
                                            entitiesUpdateRevision = -1;
                                            Log.Info("Server instance id was changed, resetting revision number");
                                        }
                    */
                    serverInstanceId = update.ServerInstanceId;
                    Log.Info("New server instance id: " + serverInstanceId);
                }

                Log.Info("Created: " + createCounter + " entities. Updated: " + updateCounter + " entities. Deleted: " + deleteCounter + " entities. Revision: " + entitiesUpdateRevision);

            }
            catch (Exception e)
            {
                Log.Warn("Cannot load update from server", e);

                return false;
            }
            finally
            {
                accessLock.ExitWriteLock();
            }

            Log.Info("Processing listeners");

            foreach (KeyValuePair<PersistedEntity, EntityEventType> kvp in entityEvents)
            {
                CallEntityEvent(kvp.Key, kvp.Value);
            }

            return true;
        }

        public virtual void CallEntityEvent(PersistedEntity entity, EntityEventType eventType)
        {
            var listeners = new List<Set<IEntityEventListenersNoGen>>();
            accessLock.EnterUpgradeableReadLock();
            try
            {
                for (Type entityType = entity.GetType();
                     entityType != null && !entityType.Equals(typeof(object));
                     entityType = entityType.BaseType)
                {
                    if (listenersByType.ContainsKey(entityType))
                    {
                        listeners.Add(listenersByType[entityType]);
                    }
                }
            }
            finally
            {
                accessLock.ExitUpgradeableReadLock();
            }

            foreach (var listener in listeners)
            {
                CallEntityListeners(listener, entity, eventType);
            }

        }

        #endregion

        #region Listeners

        public void AddListener(Type type, EntityEventListener listener)
        {
            if (!typeof(PersistedEntity).IsAssignableFrom(type))
                throw new ArgumentOutOfRangeException("type");

            accessLock.EnterWriteLock();
            try
            {
                if (!listenersByType.ContainsKey(type))
                {
                    listenersByType[type] = new Set<IEntityEventListenersNoGen>();
                }
                listenersByType[type].Add(new EntityEventListenersNoGenImpl(listener));
            }
            finally
            {
                accessLock.ExitWriteLock();
            }
        }

        public void RemoveListener(Type type, EntityEventListener listener)
        {
            if (!typeof(PersistedEntity).IsAssignableFrom(type))
                throw new ArgumentOutOfRangeException("type");

            accessLock.EnterWriteLock();
            try
            {
                if (!listenersByType.ContainsKey(type))
                {
                    return;
                }
                listenersByType[type].Remove(new EntityEventListenersNoGenImpl(listener));
            }
            finally
            {
                accessLock.ExitWriteLock();
            }
        }

        public void AddListener<T>(EntityEventListener<T> listener) where T : PersistedEntity
        {
            accessLock.EnterWriteLock();
            try
            {
                Type type = typeof(T);
                if (!listenersByType.ContainsKey(type))
                {
                    listenersByType[type] = new Set<IEntityEventListenersNoGen>();
                }
                listenersByType[type].Add(new EntityEventListenersNoGenImpl<T>(listener));
            }
            finally
            {
                accessLock.ExitWriteLock();
            }
        }

        public void RemoveListener<T>(EntityEventListener<T> listener) where T : PersistedEntity
        {
            accessLock.EnterWriteLock();
            try
            {
                Type type = typeof(T);
                Set<IEntityEventListenersNoGen> listeners;
                if (listenersByType.TryGetValue(type, out listeners))
                {
                    listeners.Remove(new EntityEventListenersNoGenImpl<T>(listener));
                }
            }
            finally
            {
                accessLock.ExitWriteLock();
            }
        }

        protected static void CallEntityListeners([NotNull] IEnumerable<IEntityEventListenersNoGen> listeners, PersistedEntity entity, EntityEventType eventType)
        {
            foreach (var listener in listeners.ToList())
            {
                try
                {
                    listener.Invoke(entity, eventType);
                }
                catch (Exception e)
                {
                    Log.WarnFormat("Exception in listener on entity [{0}], event type [{1}]. Exception: {2}",
                                              entity != null ? (Guid?)entity.Id : null, eventType, e);
                }
            }
        }

        #endregion Listeners
    }
}