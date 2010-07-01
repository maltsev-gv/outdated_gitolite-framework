using System;
using System.Collections.Generic;
using System.Linq;

namespace Resto.Framework.Testing.NUnitAddin
{
    internal abstract class TestDecoratorAspectBase<T> : ITestDecoratorAspect
        where T : Attribute
    {
        private static readonly Type[] AttributeTypesInternal;

        static TestDecoratorAspectBase()
        {
            AttributeTypesInternal = new[] { typeof (T) };
        }
        
        public void Decorate(NUnitTestDecorator test, IEnumerable<Attribute> attributes)
        {
            if (attributes.Count() == 0)
                return;
            Decorate(test, attributes.Cast<T>().ToArray());
        }

        public abstract void Decorate(NUnitTestDecorator test, T[] attributes);

        public Type[] AttributeTypes
        {
            get { return AttributeTypesInternal; }
        }
    }
}
