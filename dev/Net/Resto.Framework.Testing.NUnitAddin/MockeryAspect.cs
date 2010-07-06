using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Moq;

namespace Resto.Framework.Testing.NUnitAddin
{
    internal sealed class MockeryAspect : ITestDecoratorAspect
    {
        private static readonly Type TestFixtureBaseType = typeof (TestFixtureBase);
        
        public void Decorate(NUnitTestDecorator test, IEnumerable<Attribute> attributes)
        {
            if (!test.FixtureType.IsSubclassOf(TestFixtureBaseType))
                return;
            var ctx = new Context(test);
            test.AddBeforeSetUpAfterTearDown(ctx.BeforeSetUp, ctx.AfterTearDown);
        }

        public Type[] AttributeTypes
        {
            get { return new Type[] { }; }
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

            public void AfterTearDown()
            {
                ((TestFixtureBase)Test.Fixture).Mockery = null;
            }
        }
    }
}
