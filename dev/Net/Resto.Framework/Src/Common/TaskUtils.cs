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
        /// Получить задачу, которая закончится через интервал времени <paramref name="delayInMilliseconds"/>.
        /// </summary>
        /// <param name="delayInMilliseconds">
        /// Задержка, в миллисекундах.
        /// </param>
        /// <returns>
        /// Задача, которая закончится через интервал времени <paramref name="delayInMilliseconds"/>.
        /// </returns>
        /// 
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="delayInMilliseconds"/><c> &lt; 0</c>
        /// </exception>
        public static Task GetDelayTask(int delayInMilliseconds)
        {
            if (delayInMilliseconds < 0)
                throw new ArgumentOutOfRangeException("delayInMilliseconds", delayInMilliseconds, "Delay value must be nonnegative");
            return GetDelayTask(TimeSpan.FromMilliseconds(delayInMilliseconds));
        }

        /// <summary>
        /// Получить задачу, которая закончится через интервал времени <paramref name="delay"/>.
        /// </summary>
        /// <param name="delay">
        /// Задержка.
        /// </param>
        /// <returns>
        /// Задача, которая закончится через интервал времени <paramref name="delay"/>.
        /// </returns>
        /// 
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="delay"/><c> &lt; 0</c>
        /// </exception>
        public static Task GetDelayTask(TimeSpan delay)
        {
            if (delay.TotalMilliseconds < 0)
                throw new ArgumentOutOfRangeException("delay", delay, "Delay value must be nonnegative");

            var tcs = new TaskCompletionSource<object>();
            var timer = new Timer(_ => tcs.SetResult(null), null, delay, TimeSpan.FromMilliseconds(Timeout.Infinite));
            tcs.Task.ContinueWith(_ => timer.Dispose());
            return tcs.Task;
        }

        public static Task ContinueWith(this Task task, Func<AsyncCallback, object, IAsyncResult> beginMethod, Action<IAsyncResult> endMethod, object state)
        {
            if (beginMethod == null)
                throw new ArgumentNullException("beginMethod");
            if (endMethod == null)
                throw new ArgumentNullException("endMethod");

            var tcs = new TaskCompletionSource<object>(state);
            AsyncCallback callback = iar => FromAsyncCoreLogic(iar, endMethod, tcs);
            task.ContinueWith(_ => beginMethod(callback, state));
            return tcs.Task;
        }

        public static Task ContinueWith<TArg1, TArg2>(this Task task, Func<TArg1, TArg2, AsyncCallback, object, IAsyncResult> beginMethod, Action<IAsyncResult> endMethod, TArg1 arg1, TArg2 arg2, object state)
        {
            if (beginMethod == null)
                throw new ArgumentNullException("beginMethod");
            if (endMethod == null)
                throw new ArgumentNullException("endMethod");

            var tcs = new TaskCompletionSource<object>(state);
            AsyncCallback callback = iar => FromAsyncCoreLogic(iar, endMethod, tcs);
            task.ContinueWith(_ => beginMethod(arg1, arg2, callback, state));
            return tcs.Task;
        }

        private static void FromAsyncCoreLogic(IAsyncResult iar, Action<IAsyncResult> endMethod, TaskCompletionSource<object> tcs)
        {
            try
            {
                endMethod(iar);
                tcs.TrySetResult(null);
            }
            catch (OperationCanceledException oce)
            {
                tcs.TrySetCanceled();
            }
            catch (Exception e)
            {
                tcs.TrySetException(e);
            }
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
    }
}