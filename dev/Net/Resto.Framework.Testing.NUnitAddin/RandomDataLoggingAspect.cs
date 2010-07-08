using System;
using System.Collections.Generic;
using NUnit.Core;

namespace Resto.Framework.Testing.NUnitAddin
{
    internal sealed class RandomDataLoggingAspect : ITestDecoratorAspect
    {
        public void Decorate(NUnitTestDecorator test)
        {
            test.AddOnException(OnException);
            test.AddBeforeSetUpAfterTearDown(Rand.ClearLog, () => {});
        }

        public void OnException(TestResult tr)
        {
            if (tr.IsError || tr.IsFailure)
            {
                var randomizerLog = Rand.GetLog();
                if (!string.IsNullOrEmpty(randomizerLog))
                {
                    tr.SetResult(tr.ResultState, tr.Message + Environment.NewLine + randomizerLog, tr.StackTrace, tr.FailureSite);
                }
            }
            Rand.ClearLog();
        }
    }
}
