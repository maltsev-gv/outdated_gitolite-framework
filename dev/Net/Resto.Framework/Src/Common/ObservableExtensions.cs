using System;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Runtime.Serialization;
using JetBrains.Annotations;
using log4net;

namespace Resto.Framework.Common
{
    public static partial class ObservableExtensions
    {
        public static IObservable<TSource> RemotableForever<TSource>(this IObservable<TSource> source)
        {
            return new SerializableObservable<TSource>(new RemotableForeverObservable<TSource>(source));
        }

        public static IObservable<TSource> RemotableForeverWithFeedback<TSource>(this IObservable<TSource> source) where TSource : class, ISerializable
        {
            return new SerializableObservableWithFeedback<TSource>(new RemotableForeverObservable<TSource>(source));
        }
        
        public static IObservable<TSource> CatchToLog<TSource>(this IObservable<TSource> source, ILog log, string message)
        {
            return Observable.CreateWithDisposable<TSource>(observer => source.Subscribe(
                    x =>
                    {
                        try
                        {
                            observer.OnNext(x);
                        }
                        catch (Exception e)
                        {
                            log.Error(message, e);
                            try
                            {
                                observer.OnError(e);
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
