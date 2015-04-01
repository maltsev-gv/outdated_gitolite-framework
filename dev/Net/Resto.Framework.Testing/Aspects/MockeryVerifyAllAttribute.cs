using System;

using NUnit.Framework;

namespace Resto.Framework.Testing.Aspects
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public sealed class MockeryVerifyAllAttribute : Attribute, ITestAction
    {
        public void BeforeTest(TestDetails testDetails)
        { }

        public void AfterTest(TestDetails testDetails)
        {
            if (TestContext.CurrentContext.Result.Status != TestStatus.Passed)
                return;

            var testFixtureBase = testDetails.Fixture as TestFixtureBase;

            if (testFixtureBase == null)
                throw new InvalidOperationException("MockeryVerifyAttribute can be used only with tests which TestFixture is inherited from TestFixtureBase");

            testFixtureBase.Mockery.VerifyAll();
        }

        public ActionTargets Targets
        {
            get { return ActionTargets.Test; }
        }
    }
}