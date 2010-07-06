using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using NUnit.Core;
using NUnit.Core.Extensibility;
using Resto.Framework.Common;

namespace Resto.Framework.Testing.NUnitAddin
{
    [NUnitAddin(Description = "Iiko Test Decorators")]
    public class TestDecorator : ITestDecorator, IAddin
    {
        private readonly List<ITestDecoratorAspect> TestDecorators = new List<ITestDecoratorAspect>();
        
        public Test Decorate(Test test, MemberInfo member)
        {
            var nUnitTestMethod = test as NUnitTestMethod;
            if (nUnitTestMethod == null)
                return test;

            var result = new NUnitTestDecorator(nUnitTestMethod);

            var attributes = Reflect.GetAttributes(member, true)
                .Union(Reflect.GetAttributes(nUnitTestMethod.FixtureType, true), ReferenceEqualityComparer<Attribute>.Instance);

            foreach (var decorator in TestDecorators)
            {
                var attributeTypes = decorator.AttributeTypes;
                decorator.Decorate(result, attributes.Where(a => attributeTypes.Any(at => at.IsInstanceOfType(a))));
            }
            return result;
        }

        public bool Install(IExtensionHost host)
        {
            var decorators = host.GetExtensionPoint("TestDecorators");
            if (decorators == null) return false;

            TestDecorators.Add(new MockeryAspect());
            TestDecorators.Add(new RandomDataLoggingAspect());
            TestDecorators.Add(new UnityMockAspect());
            TestDecorators.Add(new UiDispatcherMockAspect());
            decorators.Install(this);
            return true;
        }
    }
}
