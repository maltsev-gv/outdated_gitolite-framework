using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using NUnit.Core;

namespace Resto.Framework.Testing.NUnitAddin
{
    internal abstract class TestDecoratorAspectBase<T> : ITestDecoratorAspect
        where T : Attribute
    {
        public void Decorate([NotNull] NUnitTestDecorator test)
        {
            var methodAttributes = Reflect.GetAttributes(test.Method, true).OfType<T>();
            var classAttributes = Reflect.GetAttributes(test.FixtureType, true).OfType<T>();
            
            if (!methodAttributes.Any() && !classAttributes.Any())
                return;
            Decorate(test, methodAttributes.ToArray(), classAttributes.ToArray());
        }

        public abstract void Decorate(NUnitTestDecorator test, T[] methodAttributes, T[] classAttributes);
    }
}
