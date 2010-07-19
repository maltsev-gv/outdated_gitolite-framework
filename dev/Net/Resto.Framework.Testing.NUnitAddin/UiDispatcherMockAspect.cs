using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Threading;
using NUnit.Core;
using Resto.Framework.Common;

namespace Resto.Framework.Testing.NUnitAddin
{
    internal sealed class UiDispatcherMockAspect : TestDecoratorAspectBase<UiDispatcherMockAttribute>
    {
        public static readonly FieldInfo DispatcherHelperUiDispatcherField;

        static UiDispatcherMockAspect()
        {
            DispatcherHelperUiDispatcherField = 
                typeof(UiDispatcher).GetFields(BindingFlags.Static | BindingFlags.NonPublic).Single(fi => fi.Name == "appDispatcher");
        }

        public override void Decorate(NUnitTestDecorator test, UiDispatcherMockAttribute[] methodAttributes, UiDispatcherMockAttribute[] classAttributes)
        {
            var ctx = new Context();
            test.AddBeforeSetUpAfterTearDown(ctx.BeforeSetup, ctx.AfterTeardown);
        }

        private class Context
        {
            private object oldDispatcher;

            public void BeforeSetup()
            {
                oldDispatcher = DispatcherHelperUiDispatcherField.GetValue(null);
                DispatcherHelperUiDispatcherField.SetValue(null, Dispatcher.CurrentDispatcher);
            }

            public void AfterTeardown(TestResult testResult)
            {
                DispatcherHelperUiDispatcherField.SetValue(null, oldDispatcher);
            }
        }
    }
}
