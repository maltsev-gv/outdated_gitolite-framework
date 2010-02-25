using System;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace Resto.Framework.Common
{
    public static partial class UiDispatcher
    {
        public static TResult ExecuteInAnotherThread<TResult>(this Func<TResult> func)
        {
            var state = new FuncContext<object, object, object, object, TResult>(func);
            return ExecuteInAnotherThreadInternal<TResult>(state.Frame, state.Execute0, state.HandleResult);
        }

        public static TResult ExecuteInAnotherThread<T1, TResult>(this Func<T1, TResult> func, T1 arg1)
        {
            var state = new FuncContext<T1, object, object, object, TResult>(func, arg1);
            return ExecuteInAnotherThreadInternal<TResult>(state.Frame, state.Execute1, state.HandleResult);
        }

        public static TResult ExecuteInAnotherThread<T1, T2, TResult>(this Func<T1, T2, TResult> func, T1 arg1, T2 arg2)
        {
            var state = new FuncContext<T1, T2, object, object, TResult>(func, arg1, arg2);
            return ExecuteInAnotherThreadInternal<TResult>(state.Frame, state.Execute2, state.HandleResult);
        }

        public static TResult ExecuteInAnotherThread<T1, T2, T3, TResult>(this Func<T1, T2, T3, TResult> func, T1 arg1, T2 arg2, T3 arg3)
        {
            var state = new FuncContext<T1, T2, T3, object, TResult>(func, arg1, arg2, arg3);
            return ExecuteInAnotherThreadInternal<TResult>(state.Frame, state.Execute3, state.HandleResult);
        }

        public static TResult ExecuteInAnotherThread<T1, T2, T3, T4, TResult>(this Func<T1, T2, T3, T4, TResult> func, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        {
            var state = new FuncContext<T1, T2, T3, T4, TResult>(func, arg1, arg2, arg3, arg4);
            return ExecuteInAnotherThreadInternal<TResult>(state.Frame, state.Execute4, state.HandleResult);
        }
        
        public static void ExecuteInAnotherThread(this Action action)
        {
            var state = new ActionContext<object, object, object, object>(action);
            ExecuteInAnotherThreadInternal(state.Frame, state.Execute0, state.HandleResult);
        }

        public static void ExecuteInAnotherThread<T1>(this Action<T1> action, T1 arg1)
        {
            var state = new ActionContext<T1, object, object, object>(action, arg1);
            ExecuteInAnotherThreadInternal(state.Frame, state.Execute1, state.HandleResult);
        }

        public static void ExecuteInAnotherThread<T1, T2>(this Action<T1, T2> action, T1 arg1, T2 arg2)
        {
            var state = new ActionContext<T1, T2, object, object>(action, arg1, arg2);
            ExecuteInAnotherThreadInternal(state.Frame, state.Execute2, state.HandleResult);
        }

        public static void ExecuteInAnotherThread<T1, T2, T3>(this Action<T1, T2, T3> action, T1 arg1, T2 arg2, T3 arg3)
        {
            var state = new ActionContext<T1, T2, T3, object>(action, arg1, arg2, arg3);
            ExecuteInAnotherThreadInternal(state.Frame, state.Execute3, state.HandleResult);
        }

        public static void ExecuteInAnotherThread<T1, T2, T3, T4>(this Action<T1, T2, T3, T4> action, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        {
            var state = new ActionContext<T1, T2, T3, T4>(action, arg1, arg2, arg3, arg4);
            ExecuteInAnotherThreadInternal(state.Frame, state.Execute4, state.HandleResult);
        }

        #region Infrastructure
        private static TResult ExecuteInAnotherThreadInternal<TResult>(DispatcherFrame frame, Func<TResult> execute, Action<Task<TResult>> handle)
        {
            CurrentDispatcher.VerifyAccess();
            var task = Task<TResult>.Factory.StartNew(execute);
            task.ContinueWith(handle);
            Dispatcher.PushFrame(frame);
            return task.Result;
        }

        private static void ExecuteInAnotherThreadInternal(DispatcherFrame frame, Action execute, Action<Task> handle)
        {
            CurrentDispatcher.VerifyAccess();
            var task = Task.Factory.StartNew(execute);
            task.ContinueWith(handle);
            Dispatcher.PushFrame(frame);
        }

        private static void ReThrowException(AggregateException ex)
        {
            throw new AggregateException("Exception in task started async from UI dispatcher", ex);
        }

        private static void StopFrame(DispatcherFrame frame)
        {
            frame.Continue = false;
        }

        private class Context<T1, T2, T3, T4>
        {
            public readonly DispatcherFrame Frame;
            protected readonly Delegate D;
            protected readonly T1 Arg1;
            protected readonly T2 Arg2;
            protected readonly T3 Arg3;
            protected readonly T4 Arg4;

            protected Context(Delegate d, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
            {
                Frame = new DispatcherFrame();
                Arg1 = arg1;
                Arg2 = arg2;
                Arg3 = arg3;
                Arg4 = arg4;
                D = d;
            }

            public void HandleResult(Task task)
            {
                if (task.IsFaulted)
                    ExecuteAsync(ReThrowException, task.Exception);
                else if (task.IsCanceled)
                    /*TODO добавить логику отмены, когда она понадобится*/;
                else
                    ExecuteAsync(StopFrame, Frame);
            }
        }

        private class FuncContext<T1, T2, T3, T4, TResult> : Context<T1, T2, T3, T4>
        {
            public FuncContext(Delegate func)
                : this(func, default(T1), default(T2), default(T3), default(T4)) { }
            public FuncContext(Delegate func, T1 arg1)
                : this(func, arg1, default(T2), default(T3), default(T4)) { }
            public FuncContext(Delegate func, T1 arg1, T2 arg2)
                : this (func, arg1, arg2, default(T3), default(T4)) { }
            public FuncContext(Delegate func, T1 arg1, T2 arg2, T3 arg3)
                : this(func, arg1, arg2, arg3, default(T4)) { }
            public FuncContext(Delegate func, T1 arg1, T2 arg2, T3 arg3, T4 arg4) 
                : base(func, arg1, arg2, arg3, arg4) { }

            public TResult Execute0()
            {
                return ((Func<TResult>) D)();
            }
            public TResult Execute1()
            {
                return ((Func<T1, TResult>)D)(Arg1);
            }
            public TResult Execute2()
            {
                return ((Func<T1, T2, TResult>)D)(Arg1, Arg2);
            }
            public TResult Execute3()
            {
                return ((Func<T1, T2, T3, TResult>)D)(Arg1, Arg2, Arg3);
            }
            public TResult Execute4()
            {
                return ((Func<T1, T2, T3, T4, TResult>)D)(Arg1, Arg2, Arg3, Arg4);
            }
        }
        
        private class ActionContext<T1, T2, T3, T4> : Context<T1, T2, T3, T4>
        {
            public ActionContext(Delegate action)
                : base(action, default(T1), default(T2), default(T3), default(T4)) { }
            public ActionContext(Delegate action, T1 arg1)
                : base(action, arg1, default(T2), default(T3), default(T4)) { }
            public ActionContext(Delegate action, T1 arg1, T2 arg2)
                : base(action, arg1, arg2, default(T3), default(T4)) { }
            public ActionContext(Delegate action, T1 arg1, T2 arg2, T3 arg3)
                : base(action, arg1, arg2, arg3, default(T4)) { }
            public ActionContext(Delegate action, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
                : base(action, arg1, arg2, arg3, arg4) { }

            public void Execute0()
            {
                ((Action)D)();
            }
            public void Execute1()
            {
                ((Action<T1>)D)(Arg1);
            }
            public void Execute2()
            {
                ((Action<T1, T2>)D)(Arg1, Arg2);
            }
            public void Execute3()
            {
                ((Action<T1, T2, T3>)D)(Arg1, Arg2, Arg3);
            }
            public void Execute4()
            {
                ((Action<T1, T2, T3, T4>)D)(Arg1, Arg2, Arg3, Arg4);
            }
        }
        #endregion
    }
}