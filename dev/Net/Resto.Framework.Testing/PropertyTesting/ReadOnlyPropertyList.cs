using System;
using System.Collections.Generic;

namespace Resto.Framework.Testing.PropertyTesting
{
    public class ReadOnlyPropertyList : List<IReadOnlyProperty>
    {
        public void Add<T>(Func<T> getter)
        {
            Add(new ReadOnlyProperty<T>(getter));
        }
    }
}