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
            var ctx = new Context(methodAttributes, classAttributes);
            test.AddBeforeSetUpAfterTearDown(ctx.BeforeSetup, ctx.AfterTeardown);
        }

        private class Context
        {
            private readonly CustomActionsMockAttribute[] attributes;

            public Context(IEnumerable<CustomActionsMockAttribute> methodAttributes, IEnumerable<CustomActionsMockAttribute> classAttributes)
            {
                attributes = methodAttributes.Union(classAttributes).ToArray();
            }

            public void BeforeSetup()
            {
                foreach (var attribute in attributes)
                {
                    attribute.BeforeSetup();
                }
            }

            public void AfterTeardown(TestResult testResult)
            {
                foreach (var attribute in attributes)
                {
                    attribute.AfterTeardown();
                }
            }
        }
    }
}
