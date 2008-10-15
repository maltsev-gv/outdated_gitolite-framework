using System;
using System.Collections.Generic;

namespace Resto.Framework.Testing.PropertyTesting
{
    public class PropertyList : List<IProperty>
    {
        public void Add<T>(Func<T> getter, Action<T> setter, T oldValue, T newValue)
        {
            Add(new Property<T>(getter, setter, oldValue, newValue));
        }
    }
}