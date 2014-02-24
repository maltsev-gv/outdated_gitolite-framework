using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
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
        private static readonly IList<T> EmptyList = new ReadOnlyCollection<T>(new T[] { });

        [CanBeNull]
        private readonly object data;
        #endregion

        #region Ctor
        public ImmutableSingleValueOptimizedList(T item)
        {
            data = item ?? (object)new T[] { null };
        }

        public ImmutableSingleValueOptimizedList([NotNull] IEnumerable<T> items)
        {
            if (items == null)
                throw new ArgumentNullException("items");

            var array = items.ToArray();

            if (array.Length == 0)
            {
                data = null;
            }
            else if (array.Length == 1)
            {
                if (array[0] == null)
                    data = array;
                else
                    data = array[0];
            }
            else
            {
                data = array;
            }
        }

        private ImmutableSingleValueOptimizedList([NotNull] T[] items)
        {
            Debug.Assert(items != null);
            Debug.Assert(items.Length > 1);

            data = items;
        }

        public static ImmutableSingleValueOptimizedList<T> Create<TSource>([NotNull] IList<TSource> source, [NotNull] Func<TSource, T> selector)
        {
            if (source == null)
                throw new ArgumentNullException("source");
            if (selector == null)
                throw new ArgumentNullException("selector");

            if (source.Count == 0)
                return new ImmutableSingleValueOptimizedList<T>();

            if (source.Count == 1)
                return new ImmutableSingleValueOptimizedList<T>(selector(source[0]));

            var array = new T[source.Count];
            for (var i = 0; i < array.Length; i++)
                array[i] = selector(source[i]);

            return new ImmutableSingleValueOptimizedList<T>(array);
        }
        #endregion

        #region Props
        public int Count
        {
            get
            {
                if (data == null)
                    return 0;

                var array = data as T[];
                return array != null ? array.Length : 1;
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

                var array = data as T[];
                if (array != null)
                    return array[index];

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

            var array = data as T[];
            if (array != null)
            {
                for (var i = 0; i < array.Length; i++)
                    yield return array[i];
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
            return IndexOf(item) >= 0;
        }

        public void CopyTo([NotNull] T[] target, int targetIndex)
        {
            if (target == null)
                throw new ArgumentNullException("target");
            if (targetIndex < 0)
                throw new ArgumentOutOfRangeException("targetIndex", targetIndex, "array index must be nonnegative");

            if (data == null)
                return;

            var array = data as T[];
            if (array != null)
            {
                array.CopyTo(target, targetIndex);
            }
            else
            {
                if (targetIndex >= target.Length)
                    throw new ArgumentException("number of elements is greater than the available space from targetIndex to the end of the destination array");

                target[targetIndex] = (T)data;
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

            var array = data as T[];
            if (array != null)
                return Array.IndexOf(array, item);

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

        [NotNull]
        public IList<T> AsList()
        {
            return Count == 0 ? EmptyList : this;
        }
    }
}