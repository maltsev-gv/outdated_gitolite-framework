using System;
using System.Collections.Generic;
using System.Threading;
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
        ParsedEntitiesUpdate LoadEntites();
        /// <summary>
        /// Разбирает оновление пришедшее с сервера
        /// </summary>
        /// <param name="update">Апдейт</param>
        /// <returns>Разобранные PE</returns>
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
        /// <returns></returns>
        PersistedEntity Get(Guid id);
        /// <summary>
        /// Получение объекта из EM по идентификатору и типу
        /// </summary>
        /// <typeparam name="T">Тип PE</typeparam>
        /// <param name="id"></param>
        /// <returns></returns>
        T Get<T>(Guid id) where T : PersistedEntity;
        FixedList<TEntity> GetAll<TEntity>() where TEntity : PersistedEntity;
        FixedList<TEntity> GetAllNotDeleted<TEntity>() where TEntity : PersistedEntity;
        FixedList<TEntity> GetAll<TEntity>(Func<TEntity, bool> filter) where TEntity : PersistedEntity;
        FixedList<TEntity> GetAllNotDeleted<TEntity>(Func<TEntity, bool> filter) where TEntity : PersistedEntity;
        TEntity GetSingleton<TEntity>() where TEntity : PersistedEntity;
        TEntity GetSingleton<TEntity>(bool raiseExceptionOnIncorrectState) where TEntity : PersistedEntity;
        TEntity CreateDetachedCopy<TEntity>(TEntity mainEntity) where TEntity : PersistedEntity;
        TEntity Merge<TEntity>(TEntity entity) where TEntity : PersistedEntity;
        void CallEntityEvent(PersistedEntity entity, EntityEventType eventType);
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
        #region Shared Members

        private static readonly LogWrapper logWrapper = new LogWrapper(typeof(BaseEntityManager));

        #endregion Shared Members

        #region Data Members

        //protected readonly object updatingLock = new object();
        protected readonly ReaderWriterLockSlim accessLock = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);

        protected int entitiesUpdateRevision = -1;
        protected Guid? serverInstanceId;

        protected readonly Dictionary<Guid, PersistedEntity> entities = new Dictionary<Guid, PersistedEntity>();
        protected readonly Dictionary<Type, Set<IEntityEventListenersNoGen>> listenersByType = new Dictionary<Type, Set<IEntityEventListenersNoGen>>();
        protected readonly Dictionary<Type, EntityList<PersistedEntity>> entitiesByType = new Dictionary<Type, EntityList<PersistedEntity>>();

        #endregion Data Members

        #region Properties

        protected static ILog LOG
        {
            get { return logWrapper.Log; }
        }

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
                return entities.ContainsKey(id) && entities[id] is T;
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
                return entities.ContainsKey(entity.Id) && entities[entity.Id] == entity;
            }
            finally
            {
                accessLock.ExitReadLock();
            }
        }

        public virtual PersistedEntity Get(Guid id)
        {
            accessLock.EnterReadLock();
            try
            {
                if (!entities.ContainsKey(id))
                {
                    throw new RestoException("Entity with given id was not found: " + id);
                }
                return entities[id];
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
                LOG.Error(
                    string.Format("Can't find entitiy of type {0}, id: {1}", typeof(T), id), ex);
                throw;
            }
            finally
            {
                accessLock.ExitReadLock();
            }
        }

        protected static Type GetRootType(Type entityType)
        {
            Type rootType = entityType;
            while (rootType != null)
            {
                if (rootType.GetCustomAttributes(typeof(RootEntity), false).Length > 0) return rootType;
                rootType = rootType.BaseType;
            }
            throw new RestoException("Class and its superclasses are not annotated with [RootEntity]: " + entityType);
        }

        protected void Add(PersistedEntity entity)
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
                if (entitiesByType.ContainsKey(type))
                {
                    list = entitiesByType[type];
                }
                else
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
                Type type = GetRootType(entityType);
                if (!entitiesByType.ContainsKey(type)) return FixedList<TEntity>.Empty();
                EntityList<PersistedEntity> list = entitiesByType[type];
                List<TEntity> result = new List<TEntity>();

                if (entityType == type)
                {
                    foreach (PersistedEntity e in list)
                    {
                        if (!notDeleted || !e.Deleted)
                        {
                            if (filter == null || filter((TEntity)e))
                            {
                                result.Add((TEntity)e);
                            }
                        }
                    }
                    return new FixedList<TEntity>(result);
                }

                foreach (PersistedEntity e in list)
                {
                    if (e is TEntity)
                    {
                        if (!notDeleted || !e.Deleted)
                        {
                            if (filter == null || filter((TEntity)e))
                            {
                                result.Add((TEntity)e);
                            }
                        }
                    }
                }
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
                    LOG.Error(errorStr);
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
                LOG.Info("Obsolete server update revision " + update.Revision + ". Local timestamp: " + entitiesUpdateRevision);
                return false;
            }


            Dictionary<PersistedEntity, EntityEventType> entityEvents;
            accessLock.EnterWriteLock();
            try
            {
                entityEvents = new Dictionary<PersistedEntity, EntityEventType>();
                Set<Guid> existingIds = new Set<Guid>();

                int updateCounter = 0;
                int createCounter = 0;
                int deleteCounter = 0;

                foreach (ParsedEntitiesUpdateItem item in update.Items)
                {
                    existingIds.Add(item.Entity.Id);
                    if (Contains(item.Entity.Id))
                    {
                        PersistedEntity oldValue = Get(item.Entity.Id);
                        XMLConverter.ShallowCopy(item.Entity, oldValue);
                        if (item.Deleted)
                        {
                            Remove(oldValue);
                            entityEvents[oldValue] = EntityEventType.REMOVED;
                            deleteCounter++;
                        }
                        else
                        {
                            entityEvents[oldValue] = EntityEventType.UPDATED;
                            updateCounter++;
                        }
                    }
                    else if (!item.Deleted)
                    {
                        Add(item.Entity);
                        entityEvents[item.Entity] = EntityEventType.CREATED;
                        createCounter++;
                    }
                }

                if (update.FullUpdate)
                {
                    Set<Guid> containedIds = new Set<Guid>(entities.Keys);
                    foreach (Guid id in containedIds.Difference(existingIds))
                    {
                        PersistedEntity entity = Get(id);
                        // удаляем только Entity, которые присылаются с сервера
                        if (IsServerSideEntity(entity))
                        {
                            Remove(entity);
                            entityEvents[entity] = EntityEventType.REMOVED;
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
                                            LOG.Info("Server instance id was changed, resetting revision number");
                                        }
                    */
                    serverInstanceId = update.ServerInstanceId;
                    LOG.Info("New server instance id: " + serverInstanceId);
                }

                LOG.Info("Created: " + createCounter + " entities. Updated: " + updateCounter + " entities. Deleted: " + deleteCounter + " entities. Revision: " + entitiesUpdateRevision);

            }
            catch (Exception e)
            {
                LOG.Warn("Cannot load update from server", e);

                return false;
            }
            finally
            {
                accessLock.ExitWriteLock();
            }

            LOG.Info("Processing listeners");

            foreach (PersistedEntity entity in entityEvents.Keys)
            {
                EntityEventType eventType = entityEvents[entity];

                CallEntityEvent(entity, eventType);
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
                     entityType != null && !entityType.Equals(typeof (object));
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
                if (!listenersByType.ContainsKey(type))
                {
                    return;
                }
                listenersByType[type].Remove(new EntityEventListenersNoGenImpl<T>(listener));
            }
            finally
            {
                accessLock.ExitWriteLock();
            }
        }

        protected static void CallEntityListeners(Set<IEntityEventListenersNoGen> listeners, PersistedEntity entity, EntityEventType eventType)
        {
            var list = new List<IEntityEventListenersNoGen>(listeners);
            foreach (IEntityEventListenersNoGen listener in list)
            {
                try
                {
                    listener.Invoke(entity, eventType);
                }
                catch (Exception e)
                {
                    logWrapper.Log.Warn("Exception in listener", e);
                }
            }
        }

        #endregion Listeners
    }
}