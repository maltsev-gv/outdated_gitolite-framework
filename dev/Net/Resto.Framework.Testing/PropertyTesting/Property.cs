using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Resto.Framework.Testing.PropertyTesting
{
    public class Property<T> : IProperty
    {
        private Func<T> Getter { get; set; }
        private Action<T> Setter { get; set; }
        private T OldValue { get; set; }
        private T NewValue { get; set; }

        public Property(Func<T> getter, Action<T> setter, T oldValue, T newValue)
        {
            Getter = getter;
            Setter = setter;
            OldValue = oldValue;
            NewValue = newValue;
        }

        public void SetOldValue()
        {
            Setter(OldValue);
        }

        public void SetNewValue()
        {
            Setter(NewValue);
        }

        public void CheckOldValue()
        {
            Assert.AreEqual(Getter(), OldValue);
        }

        public void CheckNewValue()
        {
            Assert.AreEqual(Getter(), NewValue);
        }
    }
}