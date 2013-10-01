using System;
using System.Diagnostics;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public static partial class UiDispatcher
    {
        private static Dispatcher appDispatcher;
        private static readonly object SyncObject = new object();

        private static Dispatcher AppDispatcher
        {
            get
            {
                if (appDispatcher != null)
                    return appDispatcher;

                lock (SyncObject)
                {
                    if (appDispatcher == null)
                    {
                        Interlocked.Exchange(ref appDispatcher, Application.Current != null ? Application.Current.Dispatcher : Dispatcher.CurrentDispatcher);
                        appDispatcher.UnhandledException += HandleUiDispatcherException;
                    }
                }
                return appDispatcher;
            }
        }

        private static void HandleUiDispatcherException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            if (e.Handled)
                return;
            lock (SyncObject)
            {
                e.Handled = true;
            }
        }

        public static void VerifyAccess()
        {
            AppDispatcher.VerifyAccess();
        }
        
        public static bool CheckAccess()
        {
            return AppDispatcher.CheckAccess();
        }

        private static readonly Action DoNothing = () => { };

        public static void WaitOrPushFrame(DispatcherPriority priority)
        {
            AppDispatcher.Invoke(priority, DoNothing);
        }

        public static void WaitForIdle()
        {
            WaitOrPushFrame(DispatcherPriority.ApplicationIdle);
        }

        #region ExecuteInUiDispatcherAsync
        public static void ExecuteAsync(this Action action)
        {
            AppDispatcher.BeginInvoke(DispatcherPriority.Send, action);
        }

        public static void ExecuteAsync(this Action action, DispatcherPriority priority)
        {
            AppDispatcher.BeginInvoke(priority, action);
        }

        public static void ExecuteAsync<T1>(this Action<T1> action, T1 arg1)
        {
            AppDispatcher.BeginInvoke(DispatcherPriority.Send, action, arg1);
        }

        public static void ExecuteAsync<T1>(this Action<T1> action, T1 arg1, DispatcherPriority priority)
        {
            AppDispatcher.BeginInvoke(priority, action, arg1);
        }

        public static void ExecuteAsync<T1, T2>(this Action<T1, T2> action, T1 arg1, T2 arg2)
        {
            AppDispatcher.BeginInvoke(DispatcherPriority.Send, action, arg1, arg2);
        }

        public static void ExecuteAsync<T1, T2, T3>(this Action<T1, T2, T3> action, T1 arg1, T2 arg2, T3 arg3)
        {
            AppDispatcher.BeginInvoke(DispatcherPriority.Send, action, arg1, arg2, arg3);
        }

        public static void ExecuteAsync<TResult>(this Func<TResult> func, Action<TResult> callback)
        {
            Execute(ExecuteAsyncInternal, func, callback);
        }

        private static void ExecuteAsyncInternal<TResult>(Func<TResult> func, Action<TResult> callback)
        {
            using (AppDispatcher.DisableProcessing())
            {
                var operation = AppDispatcher.BeginInvoke(DispatcherPriority.Send, func);
                operation.Completed += (o, e) => callback((TResult)operation.Result);
            }
        }
        #endregion

        #region ExecuteInUiDispatcher
        public static void Execute([InstantHandle] this Action action)
        {
            InvokeAction(action);
        }

        public static void Execute([InstantHandle] this Action action, DispatcherPriority priority)
        {
            InvokeAction(priority, action);
        }

        public static void Execute<T1>([InstantHandle] this Action<T1> action, T1 arg1)
        {
            InvokeAction(action, arg1);
        }

        public static void Execute<T1, T2>([InstantHandle] this Action<T1, T2> action, T1 arg1, T2 arg2)
        {
            InvokeAction(action, arg1, arg2);
        }

        public static void Execute<T1, T2, T3>([InstantHandle] this Action<T1, T2, T3> action, T1 arg1, T2 arg2, T3 arg3)
        {
            InvokeAction(action, arg1, arg2, arg3);
        }

        public static TResult Execute<TResult>([InstantHandle] this Func<TResult> func)
        {
            return InvokeFunc<TResult>(func);
        }

        public static TResult Execute<TResult>([InstantHandle] this Func<TResult> func, DispatcherPriority priority)
        {
            return InvokeFunc<TResult>(priority, func);
        }

        public static TResult Execute<T1, TResult>([InstantHandle] this Func<T1, TResult> func, T1 arg1)
        {
            return InvokeFunc<TResult>(func, arg1);
        }

        public static TResult Execute<T1, T2, TResult>([InstantHandle] this Func<T1, T2, TResult> func, T1 arg1, T2 arg2)
        {
            return InvokeFunc<TResult>(func, arg1, arg2);
        }

        public static TResult Execute<T1, T2, T3, TResult>([InstantHandle] this Func<T1, T2, T3, TResult> func, T1 arg1, T2 arg2, T3 arg3)
        {
            return InvokeFunc<TResult>(func, arg1, arg2, arg3);
        }

        public static TResult Execute<T1, T2, T3, T4, TResult>([InstantHandle] this Func<T1, T2, T3, T4, TResult> func, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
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
            if (AppDispatcher.CheckAccess())
                action.DynamicInvoke(args);
            else
                InvokeActionInDispatcher(action, priority, args);
        }

        private static TResult InvokeFunc<TResult>(DispatcherPriority priority, Delegate func, params object[] args)
        {
            return AppDispatcher.CheckAccess() ? (TResult)func.DynamicInvoke(args) : InvokeFuncInDispatcher<TResult>(func, priority, args);
        }

        private static void InvokeActionInDispatcher(Delegate action, DispatcherPriority priority, params object[] args)
        {
            var result = AppDispatcher.Invoke(new Func<Delegate, object[], object>(ActionWrapper), priority, action, args);
            var exception = result as DispatcherTaskException;
            if (exception != null)
            {
                AppDispatcher.Invoke(new Action<Exception, string>(ThrowException), DispatcherPriority.Send,
                    exception.InnerException, new StackTrace(true).ToString());
            }
        }

        private static TResult InvokeFuncInDispatcher<TResult>(Delegate func, DispatcherPriority priority, params object[] args)
        {
            var result = AppDispatcher.Invoke(new Func<Delegate, object[], object>(FuncWrapper), priority, func, args);
            var exception = result as DispatcherTaskException;
            //TODO: Данная логика является некорректной, исключение должно просто пробрасываться в поток.
            //Однако, из-за проблем с перехватом непредвиденных исключений не в UI-потоке, мы вынуждены обновлять стэк-трейс и возвращать исключение в UI-поток
            //Исправить можно будет, когда все асинхронные вызовы будут корректно обрабатываться.
            if (exception != null)
            {
                AppDispatcher.Invoke(new Action<Exception, string>(ThrowException), DispatcherPriority.Send,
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

        private sealed class DispatcherTaskException : Exception
        {
            private readonly string StackTraceString;

            public DispatcherTaskException(Exception innerException, string stackTraceString)
                : base("Exception in UI AppDispatcher task", innerException)
            {
                StackTraceString = stackTraceString;
            }

            public DispatcherTaskException(Exception innerException)
                : base("Exception in UI AppDispatcher task", innerException)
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