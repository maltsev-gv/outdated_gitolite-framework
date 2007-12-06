using System;

namespace Resto.Framework.Data
{
    //This class is used to serialize entity by value
    public class ByValue<T> where T : PersistedEntity
    {
        private readonly T value;

        public ByValue(T value)
        {
            if (value == null) throw new NullReferenceException("value == null");

            this.value = value;
        }

        public T Value
        {
            get { return value; }
        }
    }

}