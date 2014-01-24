using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Immutable-список, оптимизированный для хранения 0 или 1 значения.
    /// </summary>
    /// <typeparam name="T">Тип элементов в коллекции</typeparam>
    public struct ImmutableSingleValueOptimizedList<T> : IList<T>
        where T : class
    {
        #region Fields
        [CanBeNull]
        private readonly object data;
        #endregion

        #region Ctor
        public ImmutableSingleValueOptimizedList([NotNull] IEnumerable<T> items)
        {
            if (items == null)
                throw new ArgumentNullException("items");

            var list = items.ToList();

            if (list.Count == 0)
            {
                data = null;
            }
            else if (list.Count == 1)
            {
                if (list[0] == null)
                    data = list;
                else
                    data = list[0];
            }
            else
            {
                data = list;
            }
        }
        #endregion

        #region Props
        public int Count
        {
            get
            {
                if (data == null)
                    return 0;

                var list = data as List<T>;
                return list != null ? list.Count : 1;
            }
        }

        public bool IsReadOnly
        {
            get { return true; }
        }

        public T this[int index]
        {
            get
            {
                if (data == null)
                    throw new ArgumentOutOfRangeException("index", index, "index out of range");

                var list = data as List<T>;
                if (list != null)
                    return list[index];
                
                if (index != 0)
                    throw new ArgumentOutOfRangeException("index", index, "index out of range");

                return (T)data;
            }
            set { throw new NotSupportedException(); }
        }
        #endregion

        #region Methods
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public IEnumerator<T> GetEnumerator()
        {
            if (data == null)
                yield break;

            var list = data as List<T>;
            if (list != null)
            {
                foreach (var item in list)
                    yield return item;
            }
            else
            {
                yield return (T)data;
            }
        }

        public void Add(T item)
        {
            throw new NotSupportedException();
        }

        public void Clear()
        {
            throw new NotSupportedException();
        }

        public bool Contains(T item)
        {
            if (data == null)
                return false;

            var list = data as List<T>;
            return list != null ? list.Contains(item) : data.Equals(item);
        }

        public void CopyTo([NotNull] T[] array, int arrayIndex)
        {
            if (array == null)
                throw new ArgumentNullException("array");
            if (arrayIndex < 0)
                throw new ArgumentOutOfRangeException("arrayIndex", arrayIndex, "array index must be nonnegative");

            if (data == null)
                return;

            var list = data as List<T>;
            if (list != null)
            {
                list.CopyTo(array, arrayIndex);
            }
            else
            {
                if (arrayIndex >= array.Length)
                    throw new ArgumentException("number of elements is greater than the available space from arrayIndex to the end of the destination array");

                array[arrayIndex] = (T)data;
            }
        }

        public bool Remove(T item)
        {
            throw new NotSupportedException();
        }

        public int IndexOf(T item)
        {
            if (data == null)
                return -1;

            var list = data as List<T>;
            if (list != null)
                return list.IndexOf(item);

            return data.Equals(item) ? 0 : -1;
        }

        public void Insert(int index, T item)
        {
            throw new NotSupportedException();
        }

        public void RemoveAt(int index)
        {
            throw new NotSupportedException();
        }
        #endregion
    }
}