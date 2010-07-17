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
            var testSuite = test as ParameterizedMethodSuite;
            if (testSuite != null)
            {
                for (var i = 0; i < testSuite.Tests.Count; i++)
                {
                    testSuite.Tests[i] = Decorate(testSuite.Tests[i] as Test);
                }
                return testSuite;
            }

            return Decorate(test);
        }

        private Test Decorate(Test test)
        {
            var nUnitTestMethod = test as NUnitTestMethod;
            if (nUnitTestMethod == null)
                return test;
            
            var nUnitTestDecorator = new NUnitTestDecorator(nUnitTestMethod);
            foreach (var decorator in TestDecorators)
            {
                decorator.Decorate(nUnitTestDecorator);
            }
            return nUnitTestDecorator;
        }

        public bool Install(IExtensionHost host)
        {
            var decorators = host.GetExtensionPoint("TestDecorators");
            if (decorators == null) return false;

            TestDecorators.Add(new MockeryAspect());
            TestDecorators.Add(new MockeryVerifyAspect());
            TestDecorators.Add(new MockeryVerifyAllAspect());
            TestDecorators.Add(new RandomDataLoggingAspect());
            TestDecorators.Add(new UnityMockAspect());
            TestDecorators.Add(new UiDispatcherMockAspect());
            decorators.Install(this);
            return true;
        }
    }
}
