using System;
using System.Windows.Threading;
using Moq;
using Resto.Framework.Common;
using Resto.Framework.Testing.Aspects;

namespace Resto.Framework.Testing
{
    public sealed class MockUiDispatcherAttribute : CustomActionsMockAttribute
    {
        private Dispatcher oldValue; 
        private static readonly Func<Dispatcher> GetValue = ExpressionHelper.GetStaticFieldGetter<Dispatcher>(typeof(UiDispatcher), "appDispatcher");
        private static readonly Action<Dispatcher> SetValue = ExpressionHelper.GetStaticFieldSetter<Dispatcher>(typeof(UiDispatcher), "appDispatcher");

        protected internal override void BeforeSetup(MockFactory mockery)
        {
            oldValue = GetValue();
            SetValue(Dispatcher.CurrentDispatcher);
        }

        protected internal override void AfterTeardown(MockFactory mockery)
        {
            SetValue(oldValue);
        }
    }
}
