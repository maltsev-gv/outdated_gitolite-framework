using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Threading;
using NUnit.Core;
using Resto.Framework.Common;
using Resto.Framework.Testing.Aspects;

namespace Resto.Framework.Testing.NUnitAddin
{
    internal sealed class CustomActionsMockAspect : TestDecoratorAspectBase<CustomActionsMockAttribute>
    {
        public override void Decorate(NUnitTestDecorator test, CustomActionsMockAttribute[] methodAttributes, CustomActionsMockAttribute[] classAttributes)
        {
            var ctx = new Context(test, methodAttributes, classAttributes);
            test.AddBeforeSetUpAfterTearDown(ctx.BeforeSetup, ctx.AfterTeardown);
        }

        private class Context
        {
            private readonly NUnitTestDecorator test;
            private readonly CustomActionsMockAttribute[] attributes;

            public Context(NUnitTestDecorator test, IEnumerable<CustomActionsMockAttribute> methodAttributes, IEnumerable<CustomActionsMockAttribute> classAttributes)
            {
                this.test = test;
                attributes = methodAttributes.Union(classAttributes).ToArray();
            }

            public void BeforeSetup()
            {
                var mockery = ((TestFixtureBase)test.Fixture).Mockery;
                foreach (var attribute in attributes)
                {
                    attribute.BeforeSetup(mockery);
                }
            }

            public void AfterTeardown(TestResult testResult)
            {
                var mockery = ((TestFixtureBase)test.Fixture).Mockery;
                foreach (var attribute in attributes)
                {
                    attribute.AfterTeardown(mockery);
                }
            }
        }
    }
}
