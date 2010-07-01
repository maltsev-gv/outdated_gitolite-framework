using System;
using System.Collections.Generic;
using NUnit.Core;

namespace Resto.Framework.Testing.NUnitAddin
{
    internal sealed class RandomDataLoggingAspect : ITestDecoratorAspect
    {
        public void Decorate(NUnitTestDecorator test, IEnumerable<Attribute> attributes)
        {
            test.AddOnException(OnException);
        }

        public Type[] AttributeTypes
        {
            get { return new Type[]{}; }
        }

        public void OnException(TestResult tr)
        {
            if (tr.IsError || tr.IsFailure)
            {
                var randomizerLog = Randomizer.GetLog();
                if (!string.IsNullOrEmpty(randomizerLog))
                {
                    tr.SetResult(tr.ResultState, tr.Message + Environment.NewLine + randomizerLog, tr.StackTrace, tr.FailureSite);
                }
            }
            Randomizer.ClearLog();
        }
    }
}
