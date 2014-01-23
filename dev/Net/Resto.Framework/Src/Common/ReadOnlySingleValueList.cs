using System;
using System.Collections;
using System.Collections.Generic;

using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public sealed class ReadOnlySingleValueList<T> : IList<T>
    {
        #region Fields
        private readonly T singleItem;
        #endregion

        #region Ctor
        public ReadOnlySingleValueList(T item)
        {
            singleItem = item;
        }
        #endregion

        #region Props
        public int Count
        {
            get { return 1; }
        }

        public bool IsReadOnly
        {
            get { return true; }
        }

        public T this[int index]
        {
            get
            {
                if (index != 0)
                    throw new ArgumentOutOfRangeException("index", index, "index out of range");

                return singleItem;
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
            yield return singleItem;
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
            return Equals(singleItem, item);
        }

        public void CopyTo([NotNull] T[] array, int arrayIndex)
        {
            if (array == null)
                throw new ArgumentNullException("array");
            if (arrayIndex < 0)
                throw new ArgumentOutOfRangeException("arrayIndex", arrayIndex, "array index must be nonnegative");
            if (arrayIndex >= array.Length)
                throw new ArgumentException("number of elements is greater than the available space from arrayIndex to the end of the destination array");

            array[arrayIndex] = singleItem;
        }

        public bool Remove(T item)
        {
            throw new NotSupportedException();
        }

        public int IndexOf(T item)
        {
            return Equals(singleItem, item) ? 0 : -1;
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