using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public sealed class GenericEnumeratorWrapper<T> : IEnumerator<T>
    {
        private readonly IEnumerator source;

        public GenericEnumeratorWrapper([NotNull] IEnumerator source)
        {
            this.source = source;
        }

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            return source.MoveNext();
        }

        public void Reset()
        {
            source.Reset();
        }

        public T Current
        {
            get { return (T)source.Current; }
        }

        object IEnumerator.Current
        {
            get { return source.Current; }
        }
    }
}
