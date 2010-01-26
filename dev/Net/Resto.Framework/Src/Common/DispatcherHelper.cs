using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;

namespace Resto.Front.Common.Core
{
    public static class DispatcherHelper
    {
        private static Dispatcher mainDispatcher;
        private static readonly object SyncObject = new object();

        public static Dispatcher MainDispatcher
        {
            get
            {
                lock (SyncObject)
                {
                    if (mainDispatcher == null)
                    {
                        if (Dispatcher.CurrentDispatcher != Application.Current.Dispatcher)
                        {
                            Application.Current.Dispatcher.Invoke(DispatcherPriority.Send,
                                new Action(() => mainDispatcher = Application.Current.MainWindow.Dispatcher));
                        }
                        else
                        {
                            mainDispatcher = Application.Current.MainWindow.Dispatcher;
                        }
                        mainDispatcher.UnhandledException += HandleMainDispatcherException;
                    }
                    return mainDispatcher;
                }
            }
        }

        private static void HandleMainDispatcherException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            if (e.Handled)
                return;
            lock (SyncObject)
            {
                e.Handled = true;
                //CallingThread = e.Exception;
            }
        }

        public static void VerifyMainDispatcher()
        {
            MainDispatcher.VerifyAccess();
        }

        private static readonly Action DoNothing = () => { };

        public static void WaitFor(DispatcherPriority priority)
        {
            MainDispatcher.Invoke(priority, DoNothing);
        }

        public static void WaitForIdle()
        {
            WaitFor(DispatcherPriority.ApplicationIdle);
        }

        #region ExecuteInUiDispatcherAsync

        public static void ExecuteInMainDispatcherAsync(this Action action)
        {
            MainDispatcher.BeginInvoke(DispatcherPriority.Send, action);
        }

        public static void ExecuteInMainDispatcherAsync<T1>(this Action<T1> action, T1 arg1)
        {
            MainDispatcher.BeginInvoke(DispatcherPriority.Send, action, arg1);
        }

        public static void ExecuteInMainDispatcherAsync<T1>(this Action<T1> action, T1 arg1, T1 arg2)
        {
            MainDispatcher.BeginInvoke(DispatcherPriority.Send, action, arg1, arg2);
        }

        public static void ExecuteInMainDispatcherAsync<TResult>(this Func<TResult> func, Action<TResult> callback)
        {
            ExecuteInMainDispatcher(DoExecuteInMainDispatcherAsync, func, callback);
        }

        private static void DoExecuteInMainDispatcherAsync<TResult>(Func<TResult> func, Action<TResult> callback)
        {
            using (MainDispatcher.DisableProcessing())
            {
                var operation = MainDispatcher.BeginInvoke(DispatcherPriority.Send, func);
                operation.Completed += (o, e) => callback((TResult)operation.Result);
            }
        }

        #endregion

        #region ExecuteInUiDispatcher

        public static void ExecuteInMainDispatcher(this Action action)
        {
            InvokeAction(action);
        }

        public static void ExecuteInMainDispatcher(this Action action, DispatcherPriority priority)
        {
            InvokeAction(priority, action);
        }

        public static void ExecuteInMainDispatcher<T1>(this Action<T1> action, T1 arg1)
        {
            InvokeAction(action, arg1);
        }

        public static void ExecuteInMainDispatcher<T1, T2>(this Action<T1, T2> action, T1 arg1, T2 arg2)
        {
            InvokeAction(action, arg1, arg2);
        }

        public static void ExecuteInMainDispatcher<T1, T2, T3>(this Action<T1, T2, T3> action, T1 arg1, T2 arg2, T3 arg3)
        {
            InvokeAction(action, arg1, arg2, arg3);
        }

        public static TResult ExecuteInMainDispatcher<TResult>(this Func<TResult> func)
        {
            return InvokeFunc<TResult>(func);
        }

        public static TResult ExecuteInMainDispatcher<T1, TResult>(this Func<T1, TResult> func, T1 arg1)
        {
            return InvokeFunc<TResult>(func, arg1);
        }

        public static TResult ExecuteInMainDispatcher<T1, T2, TResult>(this Func<T1, T2, TResult> func, T1 arg1, T2 arg2)
        {
            return InvokeFunc<TResult>(func, arg1, arg2);
        }

        public static TResult ExecuteInMainDispatcher<T1, T2, T3, TResult>(this Func<T1, T2, T3, TResult> func, T1 arg1, T2 arg2, T3 arg3)
        {
            return InvokeFunc<TResult>(func, arg1, arg2, arg3);
        }

        public static TResult ExecuteInMainDispatcher<T1, T2, T3, T4, TResult>(this Func<T1, T2, T3, T4, TResult> func, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        {
            return InvokeFunc<TResult>(func, arg1, arg2, arg3, arg4);
        }

        private static void InvokeAction(Delegate action, params object[] args)
        {
            InvokeAction(DispatcherPriority.Send, action, args);
        }

        private static TResult InvokeFunc<TResult>(Delegate func, params object[] args)
        {
            return InvokeFunc<TResult>(DispatcherPriority.Send, func, args);
        }

        private static void InvokeAction(DispatcherPriority priority, Delegate action, params object[] args)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
                IvnokeActionInDispatcher(action, priority, args);
            else
                action.DynamicInvoke(args);
        }

        private static TResult InvokeFunc<TResult>(DispatcherPriority priority, Delegate func, params object[] args)
        {
            return MainDispatcher != Dispatcher.CurrentDispatcher ? InvokeFuncInDispatcher<TResult>(func, priority, args) : (TResult)func.DynamicInvoke(args);
        }

        private static void IvnokeActionInDispatcher(Delegate action, DispatcherPriority priority, params object[] args)
        {
            var result = MainDispatcher.Invoke(new Func<Delegate, object[], object>(ActionWrapper), priority, action, args);
            var exception = result as DispatcherTaskException;
            if (exception != null)
            {
                MainDispatcher.Invoke(new Action<Exception, string>(ThrowException), DispatcherPriority.Send,
                    exception.InnerException, new StackTrace(true).ToString());
            }
        }

        private static TResult InvokeFuncInDispatcher<TResult>(Delegate func, DispatcherPriority priority, params object[] args)
        {
            var result = MainDispatcher.Invoke(new Func<Delegate, object[], object>(FuncWrapper), priority, func, args);
            var exception = result as DispatcherTaskException;
            if (exception != null)
            {
                MainDispatcher.Invoke(new Action<Exception, string>(ThrowException), DispatcherPriority.Send,
                    exception.InnerException, new StackTrace(true).ToString());
                return default(TResult);
            }
            return (TResult)result;
        }

        private static object ActionWrapper(Delegate action, object[] args)
        {
            try
            {
                action.DynamicInvoke(args);
                return null;
            }
            catch (Exception e)
            {
                return new DispatcherTaskException(e.InnerException);
            }
        }

        private static object FuncWrapper(Delegate func, object[] args)
        {
            try
            {
                return func.DynamicInvoke(args);
            }
            catch (Exception e)
            {
                return new DispatcherTaskException(e.InnerException);
            }
        }

        private static void ThrowException(Exception ex, string arg2)
        {
            throw new DispatcherTaskException(ex, arg2);
        }

        private class DispatcherTaskException : Exception
        {
            private readonly string StackTraceString;

            public DispatcherTaskException(Exception innerException, string stackTraceString)
                : base("Exception in main dispatcher task", innerException)
            {
                StackTraceString = stackTraceString;
            }

            public DispatcherTaskException(Exception innerException)
                : base("Exception in main dispatcher task", innerException)
            {
                
            }

            public override string StackTrace
            {
                get { return StackTraceString; }
            }
        }

        #endregion

    }
}
