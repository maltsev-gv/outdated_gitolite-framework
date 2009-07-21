using System;
using System.Threading;
using System.Windows;
using System.Windows.Threading;

namespace Resto.Front.Common.Core
{
    public static class DispatcherHelper
    {
        private static Dispatcher mainDispatcher;
        private static readonly object SyncObject = new object();
        private const string ErrorExecutingInMainDispatcher = "Exception thrown in MainDispatcher. See InnerException for details.";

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
                            var evt = new AutoResetEvent(false);
                            Application.Current.Dispatcher.BeginInvoke(
                                DispatcherPriority.Send,
                                new Action(() =>
                                    {
                                        mainDispatcher = Application.Current.MainWindow.Dispatcher;
                                        evt.Set();
                                    }));
                            evt.WaitOne();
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

        public static TResult ExecuteInMainDispacter<TResult>(this Func<TResult> func)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
            {
                Exception exToRecend = null;
                var evt = new AutoResetEvent(false);
                var result = default(TResult);
                MainDispatcher.BeginInvoke(
                    DispatcherPriority.Send,
                    new Action(delegate
                        {
                            try
                            {
                                result = func();
                            }
                            catch (Exception ex)
                            {
                                exToRecend = ex;
                            }
                            evt.Set();
                        }));
                evt.WaitOne();
                if (exToRecend != null)
                    throw new MainDispatcherException(ErrorExecutingInMainDispatcher, exToRecend);
                return result;
            }
            return func();
        }

        public static void ExecuteInMainDispacter(this Action action)
        {
            ExecuteInMainDispacter(action, DispatcherPriority.Send);
        }

        public static void ExecuteInMainDispacter(this Action action, DispatcherPriority priority)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
            {
                Exception exToRecend = null;
                var evt = new AutoResetEvent(false);
                MainDispatcher.BeginInvoke(
                    priority,
                    new Action(() =>
                        {
                            try
                            {
                                action();
                            }
                            catch (Exception ex)
                            {
                                exToRecend = ex;
                            }
                            evt.Set();
                        }));
                evt.WaitOne();
                if (exToRecend != null)
                    throw new MainDispatcherException(ErrorExecutingInMainDispatcher, exToRecend);
            }
            else
            {
                action();
            }
        }

        public static void ExecuteInMainDispacter<T1>(this Action<T1> action, T1 arg1)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
            {
                Exception exToRecend = null;
                var evt = new AutoResetEvent(false);
                MainDispatcher.BeginInvoke(
                    DispatcherPriority.Send,
                    new Action(() =>
                    {
                        try
                        {
                            action(arg1);
                        }
                        catch (Exception ex)
                        {
                            exToRecend = ex;
                        }
                        evt.Set();
                    }));
                evt.WaitOne();
                if (exToRecend != null)
                    throw new MainDispatcherException(ErrorExecutingInMainDispatcher, exToRecend);
            }
            else
            {
                action(arg1);
            }
        }

        public static void ExecuteInMainDispacter<T1, T2>(this Action<T1, T2> action, T1 arg1, T2 arg2)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
            {
                Exception exToRecend = null;
                var evt = new AutoResetEvent(false);
                MainDispatcher.BeginInvoke(
                    DispatcherPriority.Send,
                    new Action(() =>
                    {
                        try
                        {
                            action(arg1, arg2);
                        }
                        catch (Exception ex)
                        {
                            exToRecend = ex;
                        }
                        evt.Set();
                    }));
                evt.WaitOne();
                if (exToRecend != null)
                    throw new MainDispatcherException(ErrorExecutingInMainDispatcher, exToRecend);
            }
            else
            {
                action(arg1, arg2);
            }
        }

        public static void ExecuteInMainDispacter<T1, T2, T3>(this Action<T1, T2, T3> action, T1 arg1, T2 arg2, T3 arg3)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
            {
                Exception exToRecend = null;
                var evt = new AutoResetEvent(false);
                MainDispatcher.BeginInvoke(
                    DispatcherPriority.Send,
                    new Action(() =>
                    {
                        try
                        {
                            action(arg1, arg2, arg3);
                        }
                        catch (Exception ex)
                        {
                            exToRecend = ex;
                        }
                        evt.Set();
                    }));
                evt.WaitOne();
                if (exToRecend != null)
                    throw new MainDispatcherException(ErrorExecutingInMainDispatcher, exToRecend);
            }
            else
            {
                action(arg1, arg2, arg3);
            }
        }

        public static TResult ExecuteInMainDispacter<T1, TResult>(this Func<T1, TResult> func, T1 arg1)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
            {
                var evt = new AutoResetEvent(false);
                var result = default(TResult);
                MainDispatcher.BeginInvoke(
                    DispatcherPriority.Send,
                    new Action(delegate
                    {
                        result = func(arg1);
                        evt.Set();
                    }));
                evt.WaitOne();
                return result;
            }
            return func(arg1);
        }

        public static TResult ExecuteInMainDispacter<T1, T2, TResult>(this Func<T1, T2, TResult> func, T1 arg1, T2 arg2)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
            {
                var evt = new AutoResetEvent(false);
                var result = default(TResult);
                MainDispatcher.BeginInvoke(
                    DispatcherPriority.Send,
                    new Action(delegate
                    {
                        result = func(arg1, arg2);
                        evt.Set();
                    }));
                evt.WaitOne();
                return result;
            }
            return func(arg1, arg2);
        }

        public static TResult ExecuteInMainDispacter<T1, T2, T3, TResult>(this Func<T1, T2, T3, TResult> func, T1 arg1, T2 arg2, T3 arg3)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
            {
                var evt = new AutoResetEvent(false);
                var result = default(TResult);
                MainDispatcher.BeginInvoke(
                    DispatcherPriority.Send,
                    new Action(delegate
                    {
                        result = func(arg1, arg2, arg3);
                        evt.Set();
                    }));
                evt.WaitOne();
                return result;
            }
            return func(arg1, arg2, arg3);
        }

        public static TResult ExecuteInMainDispacter<T1, T2, T3, T4, TResult>(this Func<T1, T2, T3, T4, TResult> func, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        {
            if (MainDispatcher != Dispatcher.CurrentDispatcher)
            {
                var evt = new AutoResetEvent(false);
                var result = default(TResult);
                MainDispatcher.BeginInvoke(
                    DispatcherPriority.Send,
                    new Action(delegate
                    {
                        result = func(arg1, arg2, arg3, arg4);
                        evt.Set();
                    }));
                evt.WaitOne();
                return result;
            }
            return func(arg1, arg2, arg3, arg4);
        }

        #endregion
    }
}
