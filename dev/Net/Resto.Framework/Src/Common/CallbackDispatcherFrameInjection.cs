using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;

namespace Resto.Framework.Common
{
    public class CallbackDispatcherFrameInjectionBase
    {
        protected static readonly Action<CallbackDispatcherFrameInjectionBase> CallbackAction = ci =>
        {
            ci.callbackCalled = true;
            ci.Frame.Continue = false;
        };
        
        protected readonly Dispatcher Dispatcher;
        private readonly DispatcherFrame Frame;
        private bool callbackCalled;

        public CallbackDispatcherFrameInjectionBase()
        {
            Dispatcher = Dispatcher.CurrentDispatcher;
            Frame = new DispatcherFrame();
        }

        protected void EnsureResult()
        {
            if (!callbackCalled)
            {
                Dispatcher.VerifyAccess();
                Dispatcher.PushFrame(Frame);
            }
        }
    }

    public class CallbackDispatcherFrameInjection<T1> : CallbackDispatcherFrameInjectionBase
    {
        private T1 result;
        public T1 Result 
        { 
            get
            {
                EnsureResult();
                return result;
            }
        }

        public void Callback(T1 arg1)
        {
            result = arg1;
            Dispatcher.BeginInvoke(DispatcherPriority.Send, CallbackAction, this);
        }
    }
}