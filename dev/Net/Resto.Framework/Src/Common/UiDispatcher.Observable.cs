using System;
using System.Reactive.Linq;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public static partial class UiDispatcher
    {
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
