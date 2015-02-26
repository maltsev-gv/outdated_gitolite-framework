using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Набор методов для работы с <see cref="Task"/>
    /// </summary>
    public static class TaskUtils
    {
        private static readonly Task CompletedTask = ToCompletedTask<object>(null);
        private static readonly Task CanceledTask = CreateCancelledTask<object>();

        /// <summary>
        /// Создаёт консолидированную задачу, объединяющую все задачи из <paramref name="tasks"/>.
        /// Консолидирующая задача заканчивается после завершения всех задач из <paramref name="tasks"/>
        /// с «наихудшим» результатом (ошибка, отмена, успешное выполнение).
        /// </summary>
        /// <param name="factory">
        /// Фабрика для создания консолидирующей задачи.
        /// </param>
        /// <param name="tasks">
        /// Задачи, которые консолидируются.
        /// </param>
        /// <returns>
        /// Консолидированная задача.
        /// </returns>
        /// 
        /// <exception cref="ArgumentNullException">
        /// <paramref name="factory"/><c> == null</c> или <paramref name="tasks"/><c> == null</c>.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// <paramref name="tasks"/> не содержит ни одной задачи.
        /// </exception>
        public static Task Consolidate([NotNull] this TaskFactory factory, [NotNull] params Task[] tasks)
        {
            if (factory == null)
                throw new ArgumentNullException("factory");
            if (tasks == null)
                throw new ArgumentNullException("tasks");
            if (tasks.Length == 0)
                throw new ArgumentException("Tasks is empty", "tasks");

            var tcs = new TaskCompletionSource<object>();

            Task.Factory.ContinueWhenAll(tasks, _ =>
            {
                try
                {
                    Task.WaitAll(tasks);
                    tcs.SetResult(null);
                }
                catch (AggregateException ae)
                {
                    if (ae.Flatten().InnerExceptions.All(ex => ex is TaskCanceledException || ex is OperationCanceledException))
                        tcs.SetCanceled();
                    else
                        tcs.SetException(ae);
                }

            });

            return tcs.Task;
        }

        [NotNull]
        public static Task<TResult> Consolidate<TSource, TResult>([NotNull] this TaskFactory factory, [NotNull] Func<IEnumerable<TSource>, TResult> continuationFunction, [NotNull] params Task<TSource>[] tasks)
        {
            if (factory == null)
                throw new ArgumentNullException("factory");
            if (tasks == null)
                throw new ArgumentNullException("tasks");
            if (tasks.Length == 0)
                throw new ArgumentException("Tasks is empty", "tasks");

            var tcs = new TaskCompletionSource<TResult>();
            Task.Factory.ContinueWhenAll(tasks, results =>
            {
                try
                {
                    Task.WaitAll(tasks);
                    tcs.SetResult(continuationFunction(results.Select(x => x.Result)));
                }
                catch (AggregateException)
                {
                    var flattenedExceptions = results
                        .Where(result => result.Exception != null)
                        .SelectMany(result => result.Exception.Flatten().InnerExceptions);
                    if (flattenedExceptions.All(ex => ex is TaskCanceledException || ex is OperationCanceledException))
                        tcs.SetCanceled();
                    else
                        tcs.SetException(flattenedExceptions);
                }
            });

            return tcs.Task;
        }

        /// <summary>
        /// Получить задачу, которая закончится через интервал времени <paramref name="millisecondsDelay"/>.
        /// </summary>
        /// <param name="millisecondsDelay">
        /// Задержка, в миллисекундах.
        /// </param>
        /// <param name="cancellationToken">
        /// Маркёр отмены.
        /// </param>
        /// <returns>
        /// Задача, которая закончится через интервал времени <paramref name="millisecondsDelay"/>.
        /// </returns>
        /// 
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="millisecondsDelay"/><c> &lt; 0</c>
        /// </exception>
        [NotNull]
        public static Task GetDelayTask(int millisecondsDelay, CancellationToken cancellationToken = default(CancellationToken))
        {
            if (millisecondsDelay < 0)
                throw new ArgumentOutOfRangeException("millisecondsDelay", millisecondsDelay, "Delay value must be nonnegative");

            if (cancellationToken.IsCancellationRequested)
                return CanceledTask;
            if (millisecondsDelay == 0)
                return CompletedTask;

            var tcs = new TaskCompletionSource<object>();

            var timer = new Timer(_ => tcs.TrySetResult(null), null, millisecondsDelay, Timeout.Infinite);

            var ctr = cancellationToken.CanBeCanceled
                ? cancellationToken.Register(() => tcs.TrySetCanceled(), false)
                : new CancellationTokenRegistration();

            tcs.Task.ContinueWith(
                _ =>
                {
                    timer.Dispose();
                    ctr.Dispose();
                });
            return tcs.Task;
        }

        /// <summary>
        /// Получить задачу, которая закончится через интервал времени <paramref name="delay"/>.
        /// </summary>
        /// <param name="delay">
        /// Задержка.
        /// </param>
        /// <param name="cancellationToken">
        /// Маркёр отмены.
        /// </param>
        /// <returns>
        /// Задача, которая закончится через интервал времени <paramref name="delay"/>.
        /// </returns>
        /// 
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="delay"/><c> &lt; 0</c>
        /// </exception>
        [NotNull]
        public static Task GetDelayTask(TimeSpan delay, CancellationToken cancellationToken = default(CancellationToken))
        {
            var delayMilliseconds = (long)delay.TotalMilliseconds;
            if (delayMilliseconds < 0 || delayMilliseconds > int.MaxValue)
                throw new ArgumentOutOfRangeException("delay", delay, "Delay value must be nonnegative and less or equal to int.MaxValue");

            return GetDelayTask((int)delay.TotalMilliseconds, cancellationToken);
        }

        [NotNull]
        public static Task<TResult> ContinueWith<TResult>([NotNull] this Task task, [NotNull] Func<AsyncCallback, object, IAsyncResult> beginMethod, [NotNull] Func<IAsyncResult, TResult> endMethod, [CanBeNull] object state = null)
        {
            if (beginMethod == null)
                throw new ArgumentNullException("beginMethod");
            if (endMethod == null)
                throw new ArgumentNullException("endMethod");

            var tcs = new TaskCompletionSource<TResult>(state);
            Action<Action> wrapException = action =>
            {
                try
                {
                    action();
                }
                catch (OperationCanceledException)
                {
                    tcs.TrySetCanceled();
                }
                catch (Exception ex)
                {
                    tcs.TrySetException(ex);
                }
            };
            task.ContinueWith(_ => wrapException(() => beginMethod(asyncResult => wrapException(() => tcs.TrySetResult(endMethod(asyncResult))), state)));
            return tcs.Task;
        }

        /// <summary>
        /// При создании продолжений с помощью ContinueWith невозможно передать состояние, состояние родительской задачи теряется.
        /// Перегрузки ContinueWith, принимающие state, появились в .NET 4.5, соответственно, с переходом на 4.5 этот метод следует удалить.
        /// </summary>
        [NotNull]
        public static Task<T> WrapWithState<T>([NotNull] this Task<T> task, [CanBeNull] object state)
        {
            if (task == null)
                throw new ArgumentNullException("task");

            if (Equals(task.AsyncState, state))
                return task;

            var tcs = new TaskCompletionSource<T>(state);
            task.ContinueWith(x => tcs.TrySetResult(x.Result), TaskContinuationOptions.OnlyOnRanToCompletion);
            task.ContinueWith(x => tcs.TrySetException(x.Exception), TaskContinuationOptions.OnlyOnFaulted);
            task.ContinueWith(_ => tcs.TrySetCanceled(), TaskContinuationOptions.OnlyOnCanceled);
            return tcs.Task;
        }

        /// <summary>
        /// Если задача завершается исключением, пробрасывает это исключение в главный поток.
        /// </summary>    
        /// <returns>Возвращает исходную задачу (fluent-интерфейс).</returns>
        [NotNull]
        public static Task RethrowExceptionToUiThread([NotNull] this Task task)
        {
            task.ContinueWith(r => ThrowExceptionInUiThread(r.Exception), TaskContinuationOptions.OnlyOnFaulted);
            return task;
        }

        private static void ThrowExceptionInUiThread(AggregateException aggregateException)
        {
            if (aggregateException == null)
                return;
            var exception = aggregateException.InnerExceptions.Count == 1
                ? aggregateException.InnerException
                : aggregateException;
            UiDispatcher.Execute(() => { throw exception.PrepareForRethrow(); });
        }

        /// <summary>
        /// Обёртывает <paramref name="result"/> в <see cref="Task{TResult}"/>.
        /// </summary>
        /// <typeparam name="T">Тип результата.</typeparam>
        /// <param name="result">Результат возвращаемой задачи.</param>
        /// <param name="state">Состояние, которое будет использования для создания задачи (<see cref="Task.AsyncState"/>).</param>
        /// <returns>Завершённая задача в статусе <see cref="TaskStatus.RanToCompletion"/>
        /// c <see cref="Task{TResult}.Result"/> равным <paramref name="result"/>.</returns>
        [NotNull]
        [Pure]
        public static Task<T> ToCompletedTask<T>(this T result, [CanBeNull] object state = null)
        {
            var tcs = new TaskCompletionSource<T>(state);
            tcs.SetResult(result);
            return tcs.Task;
        }

        /// <summary>
        /// Создаёт задачу в статусе <see cref="TaskStatus.Canceled"/>.
        /// </summary>
        /// <typeparam name="T">Тип результата.</typeparam>
        /// <param name="state">Состояние, которое будет использования для создания задачи (<see cref="Task.AsyncState"/>).</param>
        /// <returns>Завершённая задача в статусе <see cref="TaskStatus.Canceled"/>.</returns>
        [NotNull]
        [Pure]
        public static Task<T> CreateCancelledTask<T>([CanBeNull] object state = null)
        {
            var tcs = new TaskCompletionSource<T>(state);
            tcs.SetCanceled();
            return tcs.Task;
        }

        /// <summary>
        /// Создаёт задачу в статусе <see cref="TaskStatus.Faulted"/>.
        /// </summary>
        /// <typeparam name="T">Тип результата.</typeparam>
        /// <param name="exception">Исключение, которое содержит возвращаемая задача.</param>
        /// <param name="state">Состояние, которое будет использования для создания задачи (<see cref="Task.AsyncState"/>).</param>
        /// <returns>Задача в статусе <see cref="TaskStatus.Faulted"/> со свойством <see cref="Task{T}.Exception"/> равным 
        /// параметру <paramref name="exception"/>, обернутым в <see cref="AggregateException"/>.</returns>
        /// 
        /// <exception cref="ArgumentNullException">
        /// <paramref name="exception"/>exception<c> == null</c>.
        /// </exception>
        [NotNull]
        [Pure]
        public static Task<T> CreateFaultedTask<T>([NotNull] Exception exception, [CanBeNull] object state = null)
        {
            if (exception == null)
                throw new ArgumentNullException("exception");

            var tcs = new TaskCompletionSource<T>(state);
            tcs.SetException(exception);
            return tcs.Task;
        }

        [NotNull]
        public static IAsyncResult ToAPM<TResult>([NotNull] this Task<TResult> task, AsyncCallback callback, object state)
        {
            if (task == null)
                throw new ArgumentNullException("task");

            if (task.AsyncState == state)
            {
                if (callback != null)
                    task.ContinueWith(_ => callback(task), TaskScheduler.Default);

                return task;
            }

            var tcs = new TaskCompletionSource<TResult>(state);
            task.ContinueWith(_ =>
            {
                if (task.IsFaulted)
                    tcs.SetException(task.Exception.InnerExceptions);
                else if (task.IsCanceled)
                    tcs.SetCanceled();
                else
                    tcs.SetResult(task.Result);

                if (callback != null)
                    callback(tcs.Task);

            }, TaskScheduler.Default);
            return tcs.Task; 
        }

        [NotNull]
        public static IAsyncResult ToAPM([NotNull] this Task task, AsyncCallback callback, object state)
        {
            if (task == null)
                throw new ArgumentNullException("task");

            if (task.AsyncState == state)
            {
                if (callback != null)
                    task.ContinueWith(_ => callback(task), TaskScheduler.Default);

                return task;
            }

            var tcs = new TaskCompletionSource<object>(state);
            task.ContinueWith(_ =>
            {
                if (task.IsFaulted)
                    tcs.SetException(task.Exception.InnerExceptions);
                else if (task.IsCanceled)
                    tcs.SetCanceled();
                else
                    tcs.SetResult(null);

                if (callback != null)
                    callback(tcs.Task);

            }, TaskScheduler.Default);
            return tcs.Task;
        }

        public static TResult EndAPMOperation<TResult>([NotNull] this IAsyncResult asyncResult)
        {
            if (asyncResult == null)
                throw new ArgumentNullException("asyncResult");

            var task = (Task<TResult>)asyncResult;

            try
            {
                return task.Result;
            }
            catch (AggregateException e)
            {
                if (e.InnerExceptions.Count == 1)
                    throw e.InnerException.PrepareForRethrow();

                throw;
            }
        }

        public static void EndAPMOperation([NotNull] this IAsyncResult asyncResult)
        {
            if (asyncResult == null)
                throw new ArgumentNullException("asyncResult");

            var task = (Task)asyncResult;

            try
            {
                task.Wait();
            }
            catch (AggregateException e)
            {
                if (e.InnerExceptions.Count == 1)
                    throw e.InnerException.PrepareForRethrow();

                throw;
            }
        }
    }
}