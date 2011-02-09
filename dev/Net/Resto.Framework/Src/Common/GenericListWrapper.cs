using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public sealed class GenericListWrapper<T> : IList<T>
    {
        private readonly IList source;

        public GenericListWrapper([NotNull] IList source)
        {
            if (source == null)
                throw new ArgumentNullException("source");

            this.source = source;
        }

        public IEnumerator<T> GetEnumerator()
        {
            return new GenericEnumeratorWrapper<T>(source.GetEnumerator());
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return source.GetEnumerator();
        }

        public void Add(T item)
        {
            source.Add(item);
        }

        public void Clear()
        {
            source.Clear();
        }

        public bool Contains(T item)
        {
            return source.Contains(item);
        }

        public void CopyTo(T[] array, int arrayIndex)
        {
            source.CopyTo(array, arrayIndex);
        }

        public bool Remove(T item)
        {
            if (!source.Contains(item))
                return false;

            source.Remove(item);
            return true;
        }

        public int Count
        {
            get { return source.Count; }
        }

        public bool IsReadOnly
        {
            get { return source.IsReadOnly; }
        }

        public int IndexOf(T item)
        {
            return source.IndexOf(item);
        }

        public void Insert(int index, T item)
        {
            source.Insert(index, item);
        }

        public void RemoveAt(int index)
        {
            source.RemoveAt(index);
        }

        public T this[int index]
        {
            get { return (T)source[index]; }
            set { source[index] = value; }
        }
    }
}
