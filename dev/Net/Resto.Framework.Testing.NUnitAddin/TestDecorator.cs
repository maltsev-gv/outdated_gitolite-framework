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
        private readonly List<ITestDecoratorAspect> testDecorators = new List<ITestDecoratorAspect>();
        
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
            foreach (var decorator in testDecorators)
            {
                decorator.Decorate(nUnitTestDecorator);
            }
            return nUnitTestDecorator;
        }

        public bool Install(IExtensionHost host)
        {
            var decorators = host.GetExtensionPoint("TestDecorators");
            if (decorators == null) return false;

            //Важно! Порядок в списке определяет порядок вызова аспектов.
            testDecorators.Add(new ResetLazyObjectAspect());
            testDecorators.Add(new MockeryAspect());
            testDecorators.Add(new MockFieldAspect());
            testDecorators.Add(new MockeryVerifyAspect());
            testDecorators.Add(new MockeryVerifyAllAspect());
            testDecorators.Add(new RandomDataLoggingAspect());
            testDecorators.Add(new UnityMockAspect());
            testDecorators.Add(new CustomActionsMockAspect());
            decorators.Install(this);
            return true;
        }
    }
}
