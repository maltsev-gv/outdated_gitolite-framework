using System;
using System.Reactive.Linq;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public static partial class UiDispatcher
    {
        /// <summary>
        /// Уведомляет наблюдателей в потоке диспетчера.
        /// </summary>
        /// <remarks>
        /// Если входящее уведомление приходит из потока диспетчера, наблюдатели уведомляются синхронно.
        /// Если входящее уведомление приходит не из потока диспетчера, наблюдатели уведомляются асинхронно.
        /// </remarks>
        public static IObservable<TSource> ObserveOnUiDispatcher<TSource>([NotNull] this IObservable<TSource> source)
        {
            if (source == null)
                throw new ArgumentNullException("source");

            return Observable.Create<TSource>(observer => source.Subscribe(
                x => {
                    if (CheckAccess())
                        observer.OnNext(x);
                    else
                        ExecuteAsync(observer.OnNext, x);
                },
                e => {
                    if (CheckAccess())
                        observer.OnError(e);
                    else
                        ExecuteAsync(observer.OnError, e);
                },
                () => {
                    if (CheckAccess())
                        observer.OnCompleted();
                    else
                        ExecuteAsync(observer.OnCompleted);
                }
            ));
        }
    }
}