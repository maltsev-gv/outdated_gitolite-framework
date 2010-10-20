using System;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.Linq;
using log4net;

namespace Resto.Framework.Common
{
    public static class ObservableExtensions
    {
        public static IObservable<TSource> CatchToLog<TSource>(this IObservable<TSource> source, ILog log, string message)
        {
            Contract.Requires(source != null);
            Contract.Requires(log != null);

            return Observable.CreateWithDisposable<TSource>(observer => source.Subscribe(
                    x =>
                    {
                        try
                        {
                            observer.OnNext(x);
                        }
                        catch (Exception e)
                        {
                            try
                            {
                                observer.OnError(e);
                                log.Error(message, e);
                            } 
                            catch (Exception ex)
                            {
                                log.Error(message, ex);
                            }
                        }
                    },
                    x =>
                    {
                        try
                        {
                            observer.OnError(x);
                        }
                        catch (Exception e)
                        {
                            log.Error(message, e);
                        }
                    },
                    () =>
                    {
                        try
                        {
                            observer.OnCompleted();
                        }
                        catch (Exception e)
                        {
                            log.Error(message, e);
                        }
                    }
                ));
        }
    }
}
