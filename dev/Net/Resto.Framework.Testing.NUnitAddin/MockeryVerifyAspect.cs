using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NUnit.Core;
using Resto.Framework.Testing.Aspects;

namespace Resto.Framework.Testing.NUnitAddin
{
    internal class MockeryVerifyAspect : TestDecoratorAspectBase<MockeryVerifyAttribute>
    {
        public override void Decorate(NUnitTestDecorator test, MockeryVerifyAttribute[] methodAttributes, MockeryVerifyAttribute[] classAttributes)
        {
            if (methodAttributes.Length > 0 || classAttributes.Length > 0)
                test.AddBeforeSetUpAfterTearDown(() => { }, tr => AfterTearDown(tr, test));
        }

        private static void AfterTearDown(TestResult testResult, Test test)
        {
            if (!testResult.IsSuccess)
                return;

            if (!(test.Fixture is TestFixtureBase))
                throw new InvalidOperationException("MockeryVerifyAttribute can be used only with tests which TestFixture is inherited from TestFixtureBase");
            var testBase = (TestFixtureBase)test.Fixture;
            testBase.Mockery.Verify();
        }
    }
}
