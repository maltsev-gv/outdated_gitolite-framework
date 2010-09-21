using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using NUnit.Core;
using Resto.Framework.Common;

namespace Resto.Framework.Testing.NUnitAddin
{
    internal class ResetLazyObjectAspect : ITestDecoratorAspect
    {
        public void Decorate(NUnitTestDecorator test)
        {
            test.AddBeforeSetUpAfterTearDown(() => {}, ResetLazyObjects);
        }

        private static void ResetLazyObjects(TestResult obj)
        {
            typeof (LazyObject).GetMethod("ResetAll", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, new object[0]);
        }
    }
}
