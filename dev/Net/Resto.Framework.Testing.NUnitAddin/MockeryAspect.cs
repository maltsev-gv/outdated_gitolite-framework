using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Moq;
using NUnit.Core;

namespace Resto.Framework.Testing.NUnitAddin
{
    internal sealed class MockeryAspect : ITestDecoratorAspect
    {
        private static readonly Type TestFixtureBaseType = typeof (TestFixtureBase);
        
        public void Decorate(NUnitTestDecorator test)
        {
            if (!test.FixtureType.IsSubclassOf(TestFixtureBaseType))
                return;
            var ctx = new Context(test);
            test.AddBeforeSetUpAfterTearDown(ctx.BeforeSetUp, ctx.AfterTearDown);
        }

        private class Context
        {
            private readonly NUnitTestDecorator Test;
            
            public Context(NUnitTestDecorator test)
            {
                Test = test;
            }

            public void BeforeSetUp()
            {
                ((TestFixtureBase)Test.Fixture).Mockery = new MockFactory(MockBehavior.Strict);
            }

            public void AfterTearDown(TestResult testResult)
            {
                ((TestFixtureBase)Test.Fixture).Mockery = null;
            }
        }
    }
}
