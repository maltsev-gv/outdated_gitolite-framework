using System;

using NUnit.Framework;

namespace Resto.Framework.Testing.Aspects
{
    [AttributeUsage(AttributeTargets.Assembly)]
    public class RandomDataLoggingAttribute : Attribute, ITestAction
    {
        public void BeforeTest(TestDetails testDetails)
        {}

        public void AfterTest(TestDetails testDetails)
        {
            if (TestContext.CurrentContext.Result.Status == TestStatus.Failed)
                Console.Out.WriteLine(Rand.GetLog());

            Rand.ClearLog();
        }

        public ActionTargets Targets
        {
            get { return ActionTargets.Test; }
        }
    }
}