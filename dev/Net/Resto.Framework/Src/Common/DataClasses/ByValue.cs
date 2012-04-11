using System;
using JetBrains.Annotations;

namespace Resto.Framework.Data
{
    //This class is used to serialize entity by value
    public sealed class ByValue<T> where T : CachedEntity
    {
        private readonly T value;

        public ByValue([NotNull] T value)
        {
            if (value == null)
                throw new ArgumentNullException("value");

            this.value = value;
        }

        public T Value
        {
            get { return value; }
        }
    }
}