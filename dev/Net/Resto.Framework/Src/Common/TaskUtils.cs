using System;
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
                    if (ae.Flatten().InnerExceptions.All(ex => ex is TaskCanceledException))
                        tcs.SetCanceled();
                    else
                        tcs.SetException(ae);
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

            var tcs = new TaskCompletionSource<object>();
            var timer = new Timer(_ => tcs.SetResult(null), null, delayInMilliseconds, Timeout.Infinite);
            tcs.Task.ContinueWith(_ => timer.Dispose());
            return tcs.Task;
        }
    }
}
