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

        #region ExecuteInGuiDispatcher

        public static TResult ExecuteInMainDispatcher<TResult>(this Func<TResult> func)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
            {
                var result = default(TResult);
                MainDispatcher.Invoke(DispatcherPriority.Send, new Action(() => result = func()));
                return result;
            }
            return func();
        }

        public static void ExecuteInMainDispatcher(this Action action)
        {
            ExecuteInMainDispatcher(action, DispatcherPriority.Send);
        }

        public static void ExecuteInMainDispatcher(this Action action, DispatcherPriority priority)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
                MainDispatcher.Invoke(priority, new Action(action));
            else
                action();
        }

        public static void ExecuteInMainDispatcher<T1>(this Action<T1> action, T1 arg1)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
                MainDispatcher.Invoke(DispatcherPriority.Send, new Action(() => action(arg1)));
            else
                action(arg1);
        }

        public static void ExecuteInMainDispatcher<T1, T2>(this Action<T1, T2> action, T1 arg1, T2 arg2)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
                MainDispatcher.Invoke(DispatcherPriority.Send, new Action(() => action(arg1, arg2)));
            else
                action(arg1, arg2);
        }

        public static void ExecuteInMainDispatcher<T1, T2, T3>(this Action<T1, T2, T3> action, T1 arg1, T2 arg2, T3 arg3)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
                MainDispatcher.Invoke(DispatcherPriority.Send, new Action(() => action(arg1, arg2, arg3)));
            else
                action(arg1, arg2, arg3);
        }

        public static TResult ExecuteInMainDispatcher<T1, TResult>(this Func<T1, TResult> func, T1 arg1)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
            {
                var result = default(TResult);
                MainDispatcher.Invoke(DispatcherPriority.Send, new Action(() => result = func(arg1)));
                return result;
            }
            return func(arg1);
        }

        public static TResult ExecuteInMainDispatcher<T1, T2, TResult>(this Func<T1, T2, TResult> func, T1 arg1, T2 arg2)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
            {
                var result = default(TResult);
                MainDispatcher.Invoke(DispatcherPriority.Send, new Action(() => result = func(arg1, arg2)));
                return result;
            }
            return func(arg1, arg2);
        }

        public static TResult ExecuteInMainDispatcher<T1, T2, T3, TResult>(this Func<T1, T2, T3, TResult> func, T1 arg1, T2 arg2, T3 arg3)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
            {
                var result = default(TResult);
                MainDispatcher.Invoke(DispatcherPriority.Send, new Action(() => result = func(arg1, arg2, arg3)));
                return result;
            }
            return func(arg1, arg2, arg3);
        }

        public static TResult ExecuteInMainDispatcher<T1, T2, T3, T4, TResult>(this Func<T1, T2, T3, T4, TResult> func, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
            {
                var result = default(TResult);
                MainDispatcher.BeginInvoke(DispatcherPriority.Send, new Action(() => result = func(arg1, arg2, arg3, arg4)));
                return result;
            }
            return func(arg1, arg2, arg3, arg4);
        }

        #endregion
    }
}
