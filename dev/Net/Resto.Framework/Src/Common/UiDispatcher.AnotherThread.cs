using System;
using System.Threading.Tasks;

namespace Resto.Framework.Common
{
    public static partial class UiDispatcher
    {
        public static TResult ExecuteOrPushFrame<TResult>(this Func<TResult> func)
        {
            if (CheckAccess())
                return Task<TResult>.Factory.StartNew(func).WaitOrPushFrame();
            return func();
        }
        
        public static void ExecuteOrPushFrame(this Action action)
        {
            if (CheckAccess())
                Task.Factory.StartNew(action).WaitOrPushFrame();
            else 
                action();
        }
    }
}