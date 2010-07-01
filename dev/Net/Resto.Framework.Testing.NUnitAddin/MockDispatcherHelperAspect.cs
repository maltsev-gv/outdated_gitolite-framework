using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Threading;
using Resto.Framework.Common;

namespace Resto.Framework.Testing.NUnitAddin
{
    internal sealed class MockDispatcherHelperAspect : TestDecoratorAspectBase<MockDispatcherHelperAttribute>
    {
        public static readonly FieldInfo DispatcherHelperUiDispatcherField;

        static MockDispatcherHelperAspect()
        {
            DispatcherHelperUiDispatcherField = 
                typeof(UiDispatcher).GetFields(BindingFlags.Static | BindingFlags.NonPublic).Single(fi => fi.Name == "appDispatcher");
        }
        
        public override void Decorate(NUnitTestDecorator test, MockDispatcherHelperAttribute[] attributes)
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

            public void AfterTeardown()
            {
                DispatcherHelperUiDispatcherField.SetValue(null, oldDispatcher);
            }
        }
    }
}
