using System;
using System.Collections;
using System.Collections.Generic;

namespace Resto.Framework.Data
{
    public class EntityList<TEntity> : ICollection<TEntity>, ICollection where TEntity : Entity
    {
        private readonly Dictionary<Guid, TEntity> id2entity = new Dictionary<Guid, TEntity>();
        private readonly List<TEntity> entities = new List<TEntity>();

        public void Add(TEntity entity)
        {
            if (id2entity.ContainsKey(entity.Id))
                throw new ArgumentException("Entity " + entity.GetType().Name + " with this id already exists: " + entity.Id);

            entities.Add(entity);
            id2entity[entity.Id] = entity;
        }

        public void AddAll<SEntity>(ICollection<SEntity> coll) where SEntity : TEntity
        {
            foreach (SEntity e in coll) Add(e);
        }

        public TEntity Get(Guid id)
        {
            return id2entity[id];
        }

        public bool Remove(TEntity entity)
        {
            if (!id2entity.Remove(entity.Id))
            {
                return false;
            }
            entities.Remove(entity);
            return true;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return entities.GetEnumerator();
        }

        public IEnumerator<TEntity> GetEnumerator()
        {
            return entities.GetEnumerator();
        }

        public void Clear()
        {
            entities.Clear();
            id2entity.Clear();
        }

        public bool Contains(TEntity item)
        {
            return id2entity.ContainsKey(item.Id);
        }

        public void CopyTo(TEntity[] array, int arrayIndex)
        {
            entities.CopyTo(array, arrayIndex);
        }

        public int Count
        {
            get { return entities.Count; }
        }

        public bool IsReadOnly
        {
            get { return false; }
        }

        public IList<TEntity> All()
        {
            return All<TEntity>();
        }

        public FixedList<T> All<T>() where T : TEntity
        {
            return new FixedList<T>(entities);
        }

        void ICollection.CopyTo(Array array, int index)
        {
            ((ICollection)entities).CopyTo(array, index);
        }

        public object SyncRoot
        {
            get { return ((ICollection)entities).SyncRoot; }
        }

        public bool IsSynchronized
        {
            get { return ((ICollection)entities).IsSynchronized; }
        }
    }

}