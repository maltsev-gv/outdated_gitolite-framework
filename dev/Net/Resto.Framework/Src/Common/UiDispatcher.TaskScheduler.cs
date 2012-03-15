using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Resto.Framework.Common
{
    public static partial class UiDispatcher
    {
        private static readonly Lazy<UiDispatcherTaskScheduler> SchedulerInstance =
            new Lazy<UiDispatcherTaskScheduler>(() => new UiDispatcherTaskScheduler(), true);

        public static TaskScheduler TaskScheduler
        {
            get { return SchedulerInstance.Value; }
        }

        private sealed class UiDispatcherTaskScheduler : TaskScheduler
        {
            private readonly ConcurrentQueue<Task> tasks = new ConcurrentQueue<Task>(); 

            protected override void QueueTask(Task task)
            {
                tasks.Enqueue(task);

                ExecuteAsync(() =>
                {
                    Task nextTask;
                    if (tasks.TryDequeue(out nextTask))
                        TryExecuteTask(nextTask);
                });
            }

            protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued)
            {
                return CheckAccess() && TryExecuteTask(task);
            }

            protected override IEnumerable<Task> GetScheduledTasks()
            {
                return tasks.ToArray();
            }

            public override int MaximumConcurrencyLevel
            {
                get { return 1; }
            }
        }
    }
}