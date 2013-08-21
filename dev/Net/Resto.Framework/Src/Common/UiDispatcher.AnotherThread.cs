using System;
using System.Threading;
using System.Threading.Tasks;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public static partial class UiDispatcher
    {
        public static TResult ExecuteOrPushFrame<TResult>([InstantHandle] this Func<TResult> func)
        {
            if (CheckAccess())
                return Task<TResult>.Factory.StartNew(func, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default).WaitOrPushFrame();
            return func();
        }

        public static void ExecuteOrPushFrame([InstantHandle] this Action action)
        {
            if (CheckAccess())
                Task.Factory.StartNew(action, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default).WaitOrPushFrame();
            else
                action();
        }
    }
}