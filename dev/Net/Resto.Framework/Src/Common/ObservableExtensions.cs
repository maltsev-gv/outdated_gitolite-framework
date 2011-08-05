using System;
using System.Collections.Generic;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Runtime.Serialization;
using JetBrains.Annotations;
using log4net;

namespace Resto.Framework.Common
{
    public static partial class ObservableExtensions
    {
        public static ISubject<T> IgnoreNext<T>([NotNull] this ISubject<T> subject)
        {
            if (subject == null)
                throw new ArgumentNullException("subject");

            var wrapper = new Subject<T>();
            wrapper.Where(_ => false).Subscribe(subject);
            return wrapper;
        }

        public static IObservable<List<T>> AggregateToList<T>([NotNull] this IObservable<T> observable)
        {
            if (observable == null)
                throw new ArgumentNullException("observable");

            return observable.Aggregate(new List<T>(), (lst, item) => { lst.Add(item); return lst; });
        }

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
            return Observable.Create<TSource>(observer => source.Subscribe(
                    x =>
                    {
                        try
                        {
                            observer.OnNext(x);
                        }
                        catch (Exception e)
                        {
                            log.Error(message, e);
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

    /// <summary>
    /// Subject с быстрой отпиской (в стандартном Subject'е пока что используется List<typeparamref name="T"/>)
    /// Использовать только в случае, когда нужна оптимизация отписки. Во всех остальных случаях использовать Subject<typeparamref name="T"/>
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public sealed class LinkedListSubject<T> : ISubject<T>
    {
        private readonly LinkedList<IObserver<T>> observers = new LinkedList<IObserver<T>>();
        
        public void OnNext(T value)
        {
            var local = GetLocalCopy();
            foreach (var t in local)
                t.OnNext(value);
        }

        public void OnError(Exception exception) 
        {
            var local = GetLocalCopy();
            foreach (var t in local)
                t.OnError(exception);
        }

        public void OnCompleted()
        {
            var local = GetLocalCopy();
            foreach (var t in local)
                t.OnCompleted();
        }

        public IDisposable Subscribe(IObserver<T> observer)
        {
            LinkedListNode<IObserver<T>> node;
            lock (observers)
            {
                node = observers.AddLast(observer);
            }
            return Disposable.Create(() => {
                lock (observers)
                    observers.Remove(node);
            });
        }

        private IEnumerable<IObserver<T>> GetLocalCopy()
        {
            lock (observers)
            {
                var local = new IObserver<T>[observers.Count];
                observers.CopyTo(local, 0);
                return local;
            }
        }
    }
}
