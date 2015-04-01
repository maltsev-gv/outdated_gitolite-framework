using System;

using Moq;

using NUnit.Framework;

namespace Resto.Framework.Testing.Aspects
{
    public abstract class TestActionAttribute : Attribute, ITestAction
    {
        protected internal abstract void BeforeTest(MockFactory mockery);
        protected internal abstract void AfterTest();

        public void BeforeTest(TestDetails testDetails)
        {
            if (testDetails.IsSuite)
                return;

            BeforeTest(((TestFixtureBase)testDetails.Fixture).Mockery);
        }

        public void AfterTest(TestDetails testDetails)
        {
            if (testDetails.IsSuite)
                return;

            AfterTest();
        }

        public ActionTargets Targets
        {
            get { return ActionTargets.Default; }
        }
    }
}