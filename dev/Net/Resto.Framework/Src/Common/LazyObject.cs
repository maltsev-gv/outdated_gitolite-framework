using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public abstract class LazyObject
    {
        protected static readonly List<WeakReference> Refs = new List<WeakReference>();

        protected abstract void Reset();

        [UsedImplicitly]
        private static void ResetAll()
        {
            Refs.Select(wr => wr.Target).OfType<LazyObject>().Run(t => t.Reset());
        }
    }

    public class LazyObject<T> : LazyObject where T : class
    {
        private readonly Func<T> valueFactory;
        private T value;

        public LazyObject(Func<T> valueFactory)
        {
            this.valueFactory = valueFactory;
            Refs.Add(new WeakReference(this));
        }

        public T Value
        {
            get { return LazyInitializer.EnsureInitialized(ref value, valueFactory); }
        }

        protected override void Reset()
        {
            value = null;
        }
    }
}
