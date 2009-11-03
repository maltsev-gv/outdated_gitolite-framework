using System;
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
                    }
                    return mainDispatcher;
                }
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
            ExecuteInMainDispatcher(action, DispatcherPriority.Send);
        }

        public static void ExecuteInMainDispatcher(this Action action, DispatcherPriority priority)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
                MainDispatcher.Invoke(priority, action);
            else
                action();
        }

        public static void ExecuteInMainDispatcher<T1>(this Action<T1> action, T1 arg1)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
                MainDispatcher.Invoke(DispatcherPriority.Send, action, arg1);
            else
                action(arg1);
        }

        public static void ExecuteInMainDispatcher<T1, T2>(this Action<T1, T2> action, T1 arg1, T2 arg2)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
                MainDispatcher.Invoke(DispatcherPriority.Send, action, arg1, arg2);
            else
                action(arg1, arg2);
        }

        public static void ExecuteInMainDispatcher<T1, T2, T3>(this Action<T1, T2, T3> action, T1 arg1, T2 arg2, T3 arg3)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
                MainDispatcher.Invoke(DispatcherPriority.Send, action, arg1, arg2, arg3);
            else
                action(arg1, arg2, arg3);
        }

        public static TResult ExecuteInMainDispatcher<TResult>(this Func<TResult> func)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
                return (TResult)MainDispatcher.Invoke(DispatcherPriority.Send, func);
            return func();
        }

        public static TResult ExecuteInMainDispatcher<T1, TResult>(this Func<T1, TResult> func, T1 arg1)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
            {
                return (TResult)MainDispatcher.Invoke(DispatcherPriority.Send, func, arg1);
            }
            return func(arg1);
        }

        public static TResult ExecuteInMainDispatcher<T1, T2, TResult>(this Func<T1, T2, TResult> func, T1 arg1, T2 arg2)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
            {
                return (TResult)MainDispatcher.Invoke(DispatcherPriority.Send, func, arg1, arg2);
            }
            return func(arg1, arg2);
        }

        public static TResult ExecuteInMainDispatcher<T1, T2, T3, TResult>(this Func<T1, T2, T3, TResult> func, T1 arg1, T2 arg2, T3 arg3)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
                return (TResult)MainDispatcher.Invoke(DispatcherPriority.Send, func, arg1, arg2, arg3);
            return func(arg1, arg2, arg3);
        }

        public static TResult ExecuteInMainDispatcher<T1, T2, T3, T4, TResult>(this Func<T1, T2, T3, T4, TResult> func, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
                return (TResult)MainDispatcher.Invoke(DispatcherPriority.Send, func, arg1, arg2, arg3, arg4);
            return func(arg1, arg2, arg3, arg4);
        }

        #endregion
    }
}
