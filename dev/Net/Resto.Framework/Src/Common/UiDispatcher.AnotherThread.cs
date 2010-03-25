using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;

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

        [Obsolete("Use ExecuteOrPushFrame instead")]
        public static TResult ExecuteInAnotherThread<TResult>(this Func<TResult> func)
        {
            var context = new FuncContext<object, object, object, object, TResult>(func);
            return ExecuteFuncInAnotherThreadInternal(context.Frame, context.Execute0, context);
        }

        [Obsolete("Use ExecuteOrPushFrame instead")]
        public static TResult ExecuteInAnotherThread<T1, TResult>(this Func<T1, TResult> func, T1 arg1)
        {
            var context = new FuncContext<T1, object, object, object, TResult>(func, arg1);
            return ExecuteFuncInAnotherThreadInternal(context.Frame, context.Execute1, context);
        }

        [Obsolete("Use ExecuteOrPushFrame instead")]
        public static TResult ExecuteInAnotherThread<T1, T2, TResult>(this Func<T1, T2, TResult> func, T1 arg1, T2 arg2)
        {
            var context = new FuncContext<T1, T2, object, object, TResult>(func, arg1, arg2);
            return ExecuteFuncInAnotherThreadInternal(context.Frame, context.Execute2, context);
        }

        [Obsolete("Use ExecuteOrPushFrame instead")]
        public static TResult ExecuteInAnotherThread<T1, T2, T3, TResult>(this Func<T1, T2, T3, TResult> func, T1 arg1, T2 arg2, T3 arg3)
        {
            var context = new FuncContext<T1, T2, T3, object, TResult>(func, arg1, arg2, arg3);
            return ExecuteFuncInAnotherThreadInternal(context.Frame, context.Execute3, context);
        }

        [Obsolete("Use ExecuteOrPushFrame instead")]
        public static TResult ExecuteInAnotherThread<T1, T2, T3, T4, TResult>(this Func<T1, T2, T3, T4, TResult> func, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        {
            var context = new FuncContext<T1, T2, T3, T4, TResult>(func, arg1, arg2, arg3, arg4);
            return ExecuteFuncInAnotherThreadInternal(context.Frame, context.Execute4, context);
        }

        [Obsolete("Use ExecuteOrPushFrame instead")]
        public static void ExecuteInAnotherThread(this Action action)
        {
            var context = new ActionContext<object, object, object, object>(action);
            ExecuteInAnotherThreadInternal(context.Frame, context.Execute0, context);
        }

        [Obsolete("Use ExecuteOrPushFrame instead")]
        public static void ExecuteInAnotherThread<T1>(this Action<T1> action, T1 arg1)
        {
            var context = new ActionContext<T1, object, object, object>(action, arg1);
            ExecuteInAnotherThreadInternal(context.Frame, context.Execute1, context);
        }

        [Obsolete("Use ExecuteOrPushFrame instead")]
        public static void ExecuteInAnotherThread<T1, T2>(this Action<T1, T2> action, T1 arg1, T2 arg2)
        {
            var context = new ActionContext<T1, T2, object, object>(action, arg1, arg2);
            ExecuteInAnotherThreadInternal(context.Frame, context.Execute2, context);
        }

        [Obsolete("Use ExecuteOrPushFrame instead")]
        public static void ExecuteInAnotherThread<T1, T2, T3>(this Action<T1, T2, T3> action, T1 arg1, T2 arg2, T3 arg3)
        {
            var context = new ActionContext<T1, T2, T3, object>(action, arg1, arg2, arg3);
            ExecuteInAnotherThreadInternal(context.Frame, context.Execute3, context);
        }

        [Obsolete("Use ExecuteOrPushFrame instead")]
        public static void ExecuteInAnotherThread<T1, T2, T3, T4>(this Action<T1, T2, T3, T4> action, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        {
            var context = new ActionContext<T1, T2, T3, T4>(action, arg1, arg2, arg3, arg4);
            ExecuteInAnotherThreadInternal(context.Frame, context.Execute4, context);
        }

        #region Infrastructure
        private static TResult ExecuteFuncInAnotherThreadInternal<TResult>(DispatcherFrame frame, Action execute, IFuncContext<TResult> context)
        {
            ExecuteInAnotherThreadInternal(frame, execute, context);
            return context.Result;
        }

        private static void ExecuteInAnotherThreadInternal(DispatcherFrame frame, Action execute, IContext context)
        {
            AppDispatcher.VerifyAccess();
            Task.Factory.StartNew(context.Handle, execute);
            Dispatcher.PushFrame(frame);
            if (context.Exception != null)
                throw context.Exception.PrepareForRethrow();
        }

        private static void StopFrame(DispatcherFrame frame)
        {
            frame.Continue = false;
        }

        private interface IContext
        {
            void Handle(object state);
            Exception Exception { get; }
        }

        private interface IFuncContext<TResult> : IContext
        {
            TResult Result { get; }
        }

        private class Context<T1, T2, T3, T4> : IContext
        {
            public readonly DispatcherFrame Frame;
            protected readonly Delegate D;
            protected readonly T1 Arg1;
            protected readonly T2 Arg2;
            protected readonly T3 Arg3;
            protected readonly T4 Arg4;

            public Exception Exception { get; private set; }

            protected Context(Delegate d, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
            {
                Frame = new DispatcherFrame();
                Arg1 = arg1;
                Arg2 = arg2;
                Arg3 = arg3;
                Arg4 = arg4;
                D = d;
            }

            public void Handle(object state)
            {
                var action = (Action)state;
                try
                {
                    action();
                }
                catch (Exception ex)
                {
                    Exception = ex;
                }
                finally
                {
                    ExecuteAsync(StopFrame, Frame);
                }
            }
        }

        private sealed class FuncContext<T1, T2, T3, T4, TResult> : Context<T1, T2, T3, T4>, IFuncContext<TResult>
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

            public TResult Result { get; private set; }

            public void Execute0()
            {
                Result = ((Func<TResult>)D)();
            }
            public void Execute1()
            {
                Result = ((Func<T1, TResult>)D)(Arg1);
            }
            public void Execute2()
            {
                Result = ((Func<T1, T2, TResult>)D)(Arg1, Arg2);
            }
            public void Execute3()
            {
                Result = ((Func<T1, T2, T3, TResult>)D)(Arg1, Arg2, Arg3);
            }
            public void Execute4()
            {
                Result = ((Func<T1, T2, T3, T4, TResult>)D)(Arg1, Arg2, Arg3, Arg4);
            }
        }
        
        private sealed class ActionContext<T1, T2, T3, T4> : Context<T1, T2, T3, T4>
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