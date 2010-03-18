using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace Resto.Framework.Common
{
    public static partial class UiDispatcher
    {
        public static void WaitOrPushFrame(this Task task)
        {
            if (!CheckAccess())
                task.Wait();
            else
            {
                var frame = new DispatcherFrame();
                task.ContinueWith(_ => frame.Continue = false);
                Dispatcher.PushFrame(frame);
                if (task.IsFaulted)
                    throw task.Exception.InnerException.PrepareForRethrow();
            }
        }

        public static TResult WaitOrPushFrame<TResult>(this Task<TResult> task)
        {
            if (!CheckAccess())
                return task.Result;

            var frame = new DispatcherFrame();
            task.ContinueWith(_ => frame.Continue = false);
            Dispatcher.PushFrame(frame);
            if (task.IsFaulted)
                throw task.Exception.InnerException.PrepareForRethrow();
            return task.Result;
        }
    }
}