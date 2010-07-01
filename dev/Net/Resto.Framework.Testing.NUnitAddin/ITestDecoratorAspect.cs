using System;
using System.Collections.Generic;

namespace Resto.Framework.Testing.NUnitAddin
{
    internal interface ITestDecoratorAspect
    {
        void Decorate(NUnitTestDecorator test, IEnumerable<Attribute> attributes);
        Type[] AttributeTypes { get; }
    }
}
