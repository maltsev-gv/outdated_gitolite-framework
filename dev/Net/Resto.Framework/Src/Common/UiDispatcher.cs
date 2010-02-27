using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;

namespace Resto.Framework.Common
{
    public static partial class UiDispatcher
    {
        private static Dispatcher currentDispatcher;
        private static readonly object SyncObject = new object();

        private static Dispatcher CurrentDispatcher
        {
            get
            {
                lock (SyncObject)
                {
                    if (currentDispatcher == null)
                    {
                        if (Dispatcher.CurrentDispatcher != Application.Current.Dispatcher)
                        {
                            Application.Current.Dispatcher.Invoke(DispatcherPriority.Send,
                                new Action(() => currentDispatcher = Application.Current.MainWindow.Dispatcher));
                        }
                        else
                        {
                            currentDispatcher = Application.Current.MainWindow.Dispatcher;
                        }
                        currentDispatcher.UnhandledException += HandleMainDispatcherException;
                    }
                    return currentDispatcher;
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
            CurrentDispatcher.VerifyAccess();
        }

        public static bool CheckAccess()
        {
            return CurrentDispatcher.CheckAccess();
        } 

        private static readonly Action DoNothing = () => { };

        public static void WaitFor(DispatcherPriority priority)
        {
            CurrentDispatcher.Invoke(priority, DoNothing);
        }

        public static void WaitForIdle()
        {
            WaitFor(DispatcherPriority.ApplicationIdle);
        }

        #region ExecuteInUiDispatcherAsync

        public static void ExecuteAsync(this Action action)
        {
            CurrentDispatcher.BeginInvoke(DispatcherPriority.Send, action);
        }

        public static void ExecuteAsync<T1>(this Action<T1> action, T1 arg1)
        {
            CurrentDispatcher.BeginInvoke(DispatcherPriority.Send, action, arg1);
        }

        public static void ExecuteAsync<T1>(this Action<T1> action, T1 arg1, DispatcherPriority priority)
        {
            CurrentDispatcher.BeginInvoke(priority, action, arg1);
        }

        public static void ExecuteAsync<T1, T2>(this Action<T1, T2> action, T1 arg1, T2 arg2)
        {
            CurrentDispatcher.BeginInvoke(DispatcherPriority.Send, action, arg1, arg2);
        }

        public static void ExecuteAsync<TResult>(this Func<TResult> func, Action<TResult> callback)
        {
            Execute(ExecuteAsyncInternal, func, callback);
        }

        private static void ExecuteAsyncInternal<TResult>(Func<TResult> func, Action<TResult> callback)
        {
            using (CurrentDispatcher.DisableProcessing())
            {
                var operation = CurrentDispatcher.BeginInvoke(DispatcherPriority.Send, func);
                operation.Completed += (o, e) => callback((TResult)operation.Result);
            }
        }

        #endregion

        #region ExecuteInUiDispatcher

        public static void Execute(this Action action)
        {
            InvokeAction(action);
        }

        public static void Execute(this Action action, DispatcherPriority priority)
        {
            InvokeAction(priority, action);
        }

        public static void Execute<T1>(this Action<T1> action, T1 arg1)
        {
            InvokeAction(action, arg1);
        }

        public static void Execute<T1, T2>(this Action<T1, T2> action, T1 arg1, T2 arg2)
        {
            InvokeAction(action, arg1, arg2);
        }

        public static void Execute<T1, T2, T3>(this Action<T1, T2, T3> action, T1 arg1, T2 arg2, T3 arg3)
        {
            InvokeAction(action, arg1, arg2, arg3);
        }

        public static TResult Execute<TResult>(this Func<TResult> func)
        {
            return InvokeFunc<TResult>(func);
        }

        public static TResult Execute<T1, TResult>(this Func<T1, TResult> func, T1 arg1)
        {
            return InvokeFunc<TResult>(func, arg1);
        }

        public static TResult Execute<T1, T2, TResult>(this Func<T1, T2, TResult> func, T1 arg1, T2 arg2)
        {
            return InvokeFunc<TResult>(func, arg1, arg2);
        }

        public static TResult Execute<T1, T2, T3, TResult>(this Func<T1, T2, T3, TResult> func, T1 arg1, T2 arg2, T3 arg3)
        {
            return InvokeFunc<TResult>(func, arg1, arg2, arg3);
        }

        public static TResult Execute<T1, T2, T3, T4, TResult>(this Func<T1, T2, T3, T4, TResult> func, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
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
            if (CurrentDispatcher != Dispatcher.CurrentDispatcher)
                IvnokeActionInDispatcher(action, priority, args);
            else
                action.DynamicInvoke(args);
        }

        private static TResult InvokeFunc<TResult>(DispatcherPriority priority, Delegate func, params object[] args)
        {
            return CurrentDispatcher != Dispatcher.CurrentDispatcher ? InvokeFuncInDispatcher<TResult>(func, priority, args) : (TResult)func.DynamicInvoke(args);
        }

        private static void IvnokeActionInDispatcher(Delegate action, DispatcherPriority priority, params object[] args)
        {
            var result = CurrentDispatcher.Invoke(new Func<Delegate, object[], object>(ActionWrapper), priority, action, args);
            var exception = result as DispatcherTaskException;
            if (exception != null)
            {
                CurrentDispatcher.Invoke(new Action<Exception, string>(ThrowException), DispatcherPriority.Send,
                    exception.InnerException, new StackTrace(true).ToString());
            }
        }

        private static TResult InvokeFuncInDispatcher<TResult>(Delegate func, DispatcherPriority priority, params object[] args)
        {
            var result = CurrentDispatcher.Invoke(new Func<Delegate, object[], object>(FuncWrapper), priority, func, args);
            var exception = result as DispatcherTaskException;
            if (exception != null)
            {
                CurrentDispatcher.Invoke(new Action<Exception, string>(ThrowException), DispatcherPriority.Send,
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

        private static void ThrowException(Exception ex, string stackTrace)
        {
            throw new DispatcherTaskException(ex, stackTrace);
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