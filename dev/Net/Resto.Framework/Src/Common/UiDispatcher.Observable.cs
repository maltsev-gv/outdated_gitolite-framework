using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;

namespace Resto.Framework.Common
{
    public static partial class UiDispatcher
    {
        public static IObservable<TSource> ObserveOnUiDispatcher<TSource>(this IObservable<TSource> source)
        {
            Contract.Requires(source != null);

            return Observable.CreateWithDisposable<TSource>(observer => source.Subscribe(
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
