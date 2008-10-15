using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Resto.Framework.Testing.PropertyTesting
{
    public class ReadOnlyProperty<T> : IReadOnlyProperty
    {
        private Func<T> Getter { get; set; }
        private T storedValue;

        public ReadOnlyProperty(Func<T> getter)
        {
            Getter = getter;
        }

        public void SaveValue()
        {
            storedValue = Getter();
        }

        public void CheckValue()
        {
            Assert.AreEqual(storedValue, Getter());
        }
    }
}