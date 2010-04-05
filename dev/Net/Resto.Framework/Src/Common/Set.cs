// Copyright (c) 2002,2003,2004, Rudiger Klaehn
// All rights reserved.
// 
// Redistribution and use in source and binary forms, with or without modification, are permitted provided that the following conditions are met:
// 
//    * Redistributions of source code must retain the above copyright notice, this list of conditions and the following disclaimer.
//    * Redistributions in binary form must reproduce the above copyright notice, this list of conditions and the following disclaimer in the documentation and/or other materials provided with the distribution.
//    * Neither the name of lambda computing nor the names of its contributors may be used to endorse or promote products derived from this software without specific prior written permission.
//
// THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT OWNER OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.

#region Using directives

using System.Data;
using System.Linq;
#endregion

namespace System.Collections.Generic
{
    [Serializable]
    public class Set<T> : ICollection<T>, ICollection
    {
        private struct Dummy
        {
        }

        private static readonly Dummy dummy = new Dummy();
        private readonly Dictionary<T, Dummy> data;

        public Set()
        {
            data = new Dictionary<T, Dummy>();
        }

        public Set(int capacity)
        {
            data = new Dictionary<T, Dummy>(capacity);
        }

        public Set(Set<T> original)
        {
            data = new Dictionary<T, Dummy>(original.data);
        }

        public Set(IEnumerable<T> original)
        {
            data = new Dictionary<T, Dummy>();
            AddRange(original);
        }

        public int Count
        {
            get { return data.Count; }
        }

        public void Add(T a)
        {
           if (IsReadOnly)
               throw new ReadOnlyException();
            data[a] = dummy;
        }

        public void AddRange(IEnumerable<T> range)
        {
            foreach (T a in range)
                Add(a);
        }

        public Set<U> ConvertAll<U>(Converter<T, U> converter)
        {
            Set<U> result = new Set<U>(Count);
            foreach (T element in this)
                result.Add(converter(element));
            return result;
        }

        public bool TrueForAll(Predicate<T> predicate)
        {
            foreach (T element in this)
                if (!predicate(element))
                    return false;
            return true;
        }

        public Set<T> FindAll(Predicate<T> predicate)
        {
            Set<T> result = new Set<T>();
            foreach (T element in this)
                if (predicate(element))
                    result.Add(element);
            return result;
        }

        public void ForEach(Action<T> action)
        {
            foreach (T element in this)
                action(element);
        }

        public void Clear()
        {
            data.Clear();
        }

        public bool Contains(T a)
        {
            return data.ContainsKey(a);
        }

        public void CopyTo(T[] array, int index)
        {
            data.Keys.CopyTo(array, index);
        }

        public bool Remove(T a)
        {
            return data.Remove(a);
        }

        public IEnumerator<T> GetEnumerator()
        {
            return data.Keys.GetEnumerator();
        }

        private bool isReadOnly;
        public bool IsReadOnly
        {
            get { return isReadOnly; }
        }

        public Set<T> AsReadOnly()
        {
            isReadOnly = true;
            return this;
        }

        public static Set<T> operator |(Set<T> a, Set<T> b)
        {
            Set<T> result = new Set<T>(a);
            result.AddRange(b);
            return result;
        }

        public Set<T> Union(IEnumerable<T> b)
        {
            return this | new Set<T>(b);
        }

        public static Set<T> operator &(Set<T> a, Set<T> b)
        {
            Set<T> result = new Set<T>();
            foreach (T element in a)
                if (b.Contains(element))
                    result.Add(element);
            return result;
        }

        public Set<T> Intersection(IEnumerable<T> b)
        {
            return this & new Set<T>(b);
        }

        public static Set<T> operator -(Set<T> a, Set<T> b)
        {
            Set<T> result = new Set<T>();
            foreach (T element in a)
                if (!b.Contains(element))
                    result.Add(element);
            return result;
        }

        public Set<T> Difference(IEnumerable<T> b)
        {
            return this - new Set<T>(b);
        }

        public static Set<T> operator ^(Set<T> a, Set<T> b)
        {
            Set<T> result = new Set<T>();
            foreach (T element in a)
                if (!b.Contains(element))
                    result.Add(element);
            foreach (T element in b)
                if (!a.Contains(element))
                    result.Add(element);
            return result;
        }

        public Set<T> SymmetricDifference(IEnumerable<T> b)
        {
            return this ^ new Set<T>(b);
        }

        public static Set<T> Empty
        {
            get { return new Set<T>(0); }
        }

        public static bool operator <=(Set<T> a, Set<T> b)
        {
            foreach (T element in a)
                if (!b.Contains(element))
                    return false;
            return true;
        }

        public static bool operator <(Set<T> a, Set<T> b)
        {
            return (a.Count < b.Count) && (a <= b);
        }

        public static bool operator ==(Set<T> a, Set<T> b)
        {
            return Equals(a, b);
        }

        public static bool operator >(Set<T> a, Set<T> b)
        {
            return b < a;
        }

        public static bool operator >=(Set<T> a, Set<T> b)
        {
            return (b <= a);
        }

        public static bool operator !=(Set<T> a, Set<T> b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            Set<T> a = this;
            Set<T> b = obj as Set<T>;
            if (b == null)
                return false;
            return (a.Count == b.Count) && (a <= b);
        }

        public override int GetHashCode()
        {
            int hashcode = 0;
            foreach (T element in this)
                hashcode ^= element.GetHashCode();
            return hashcode;
        }

        void ICollection.CopyTo(Array array, int index)
        {
            ((ICollection)data.Keys).CopyTo(array, index);
        }

        object ICollection.SyncRoot
        {
            get { return ((ICollection)data.Keys).SyncRoot; }
        }

        bool ICollection.IsSynchronized
        {
            get { return ((ICollection)data.Keys).IsSynchronized; }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((IEnumerable)data.Keys).GetEnumerator();
        }

        public static Set<T> Singleton(T value)
        {
            Set<T> result = new Set<T>();
            result.Add(value);
            return result;
        }
    }

    public class FixedList<T> : IList<T>, IList
    {
        private static readonly IList EMPTY_LIST = new List<object>();

        private readonly IList list;

        public FixedList(IList list)
        {
            this.list = list;
        }

        public static FixedList<T> Empty()
        {
            return new FixedList<T>(EMPTY_LIST);
        }

        public IEnumerator<T> GetEnumerator()
        {
            return new Enumerator(list.GetEnumerator());
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();            
        }

        /*
        public T Find(Predicate<T> match)
        {
            if (list.Count == 0)
                return null;
            for (int i = 0; i < list.Count; i++)
                if (match.Invoke((T)list[i]))
                    return (T)list[i];
            return null;
        }
         */
                
        public FixedList<T> FindAll(Predicate<T> match)
        {
            IList resList = new List<T>();
            FixedList<T> result = new FixedList<T>(resList);
            if (list.Count == 0)
                return result;
            for (int i = 0; i < list.Count; i++)
                if (match.Invoke((T)list[i]))
                    resList.Add((T)list[i]);
            return result;
        }

        private class Enumerator : IEnumerator<T>
        {
            private readonly IEnumerator enumerator;

            public Enumerator(IEnumerator enumerator)
            {
                this.enumerator = enumerator;
            }

            object IEnumerator.Current
            {
                get { return enumerator.Current; }
            }

            public T Current
            {
                get { return (T)enumerator.Current; }
            }

            public void Dispose()
            {
               
            }

            public bool MoveNext()
            {
                return enumerator.MoveNext();
            }

            public void Reset()
            {
                enumerator.Reset();
            }
        }

        public int IndexOf(T item)
        {
            return list.IndexOf(item);
        }

        public void Insert(int index, T item)
        {
            throw new NotImplementedException();
        }

        public void RemoveAt(int index)
        {
            throw new NotImplementedException();
        }

        public T this[int index]
        {
            get { return (T)list[index]; }
            set { throw new NotImplementedException(); }
        }

        public void Add(T item)
        {
            throw new NotImplementedException();
        }

        public void Clear()
        {
            throw new NotImplementedException();
        }

        public bool Contains(T item)
        {
            return list.Contains(item);
        }

        public void CopyTo(T[] array, int arrayIndex)
        {
            list.CopyTo(array, arrayIndex);
        }

        public bool Remove(T item)
        {
            list.Remove(item);
            return true;
            //throw new NotImplementedException();
        }

        public int Count
        {
            get { return list.Count; }
        }

        public bool IsReadOnly
        {
            get { return true; }
        }

        public int Add(object value)
        {
            throw new NotImplementedException();
        }

        public bool Contains(object value)
        {
            return list.Contains(value);
        }

        public int IndexOf(object value)
        {
            return list.IndexOf(value);
        }

        public void Insert(int index, object value)
        {
            throw new NotImplementedException();
        }

        public bool IsFixedSize
        {
            get { return list.IsFixedSize; }
        }

        public void Remove(object value)
        {
            throw new NotImplementedException();
        }

        object IList.this[int index]
        {
            get { return list[index]; }
            set { throw new NotImplementedException(); }
        }

        public void CopyTo(Array array, int index)
        {
            list.CopyTo(array, index);
        }

        public bool IsSynchronized
        {
            get { return list.IsSynchronized; }
        }

        public object SyncRoot
        {
            get { return list.SyncRoot; }
        }

        public override string ToString()
        {
            return list.ToString();
        }

        public FixedList<U> CastTo<U>()
        {
            return new FixedList<U>(list.Cast<U>().ToList());
        }
    }
}