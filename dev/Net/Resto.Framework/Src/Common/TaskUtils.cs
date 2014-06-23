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
        private static readonly Task CompletedTask = GetCompletedTask();
        private static readonly Task CanceledTask = GetCanceledTask();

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

        public static Task<TResult> ConvertResult<TSource, TResult>(this Task<TSource> task,
                                                                   Func<TSource, TResult> convertFunc)
        {
            var tcs = new TaskCompletionSource<TResult>();
            task.ContinueWith(
                _ =>
                    {
                        if (task.IsCanceled)
                            tcs.SetCanceled();
                        else if (task.IsFaulted && task.Exception != null)
                            tcs.SetException(task.Exception);
                        else
                        {
                            try
                            {
                                var result = convertFunc(task.Result);
                                tcs.SetResult(result);
                            }
                            catch (Exception e)
                            {
                                tcs.SetException(e);
                            }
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
        /// <returns>Завершённая задача c <see cref="Task{TResult}.Result"/> равным <paramref name="result"/>.</returns>
        [NotNull]
        [Pure]
        public static Task<T> ToCompletedTask<T>(this T result)
        {
            return result.ToCompletedTask(null);
        }

        /// <summary>
        /// Обёртывает <paramref name="result"/> в <see cref="Task{TResult}"/>.
        /// </summary>
        /// <typeparam name="T">Тип результата.</typeparam>
        /// <param name="result">Результат возвращаемой задачи.</param>
        /// <param name="state">Состояние, которое будет использования для создания задачи (<see cref="Task.AsyncState"/>).</param>
        /// <returns>Завершённая задача c <see cref="Task{TResult}.Result"/> равным <paramref name="result"/>.</returns>
        [NotNull]
        [Pure]
        public static Task<T> ToCompletedTask<T>(this T result, [CanBeNull] object state)
        {
            var tcs = new TaskCompletionSource<T>(state);
            tcs.SetResult(result);
            return tcs.Task;
        }

        [NotNull, Pure]
        private static Task GetCanceledTask()
        {
            var source = new TaskCompletionSource<object>();
            source.SetCanceled();
            return source.Task;
        }

        [NotNull, Pure]
        private static Task GetCompletedTask()
        {
            var source = new TaskCompletionSource<object>();
            source.SetResult(null);
            return source.Task;
        }
    }
}