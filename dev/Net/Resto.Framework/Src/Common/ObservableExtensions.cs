using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq.Expressions;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Runtime.Serialization;
using System.Threading;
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

        [NotNull]
        [Pure]
        public static IObservable<TDest> OfType<TSource, TDest>([NotNull] this IObservable<TSource> source)
            where TDest : TSource
        {
            if (source == null)
                throw new ArgumentNullException("source");
            return source.Where(item => item is TDest).Select(item => (TDest)(object)item);
        }

        [NotNull]
        public static IObservable<TObject> CreateObservableForPropertyChanged<TObject, TProperty>(
            [NotNull] this TObject trackingObject, [NotNull] Expression<Func<TObject, TProperty>> propertyGetterExpression)
            where TObject : class, INotifyPropertyChanged
        {
            if (trackingObject == null)
                throw new ArgumentNullException("trackingObject");
            if (propertyGetterExpression == null)
                throw new ArgumentNullException("propertyGetterExpression");

            var propertyName = ExpressionHelper.GetPropertyName(propertyGetterExpression);

            return Observable
                .FromEventPattern<PropertyChangedEventHandler, PropertyChangedEventArgs>(
                    handler => trackingObject.PropertyChanged += handler,
                    handler => trackingObject.PropertyChanged -= handler)
                .Where(evt => evt.EventArgs.PropertyName == propertyName)
                .Select(_ => trackingObject);
        }

        [NotNull]
        public static IObservable<NotifyCollectionChangedEventArgs> CreateObservableForCollectionChanged([NotNull] INotifyCollectionChanged collection)
        {
            if (collection == null)
                throw new ArgumentNullException("collection");

            return Observable
                .FromEventPattern<NotifyCollectionChangedEventHandler, NotifyCollectionChangedEventArgs>(
                    handler => collection.CollectionChanged += handler,
                    handler => collection.CollectionChanged -= handler)
                .Select(evt => evt.EventArgs);
        }

        [NotNull]
        public static IObservable<T> SkipAfter<T>([NotNull] this IObservable<T> source, [NotNull] Func<T, bool> condition)
        {
            if (source == null)
                throw new ArgumentNullException("source");
            if (condition == null)
                throw new ArgumentNullException("condition");

            return Observable.Create<T>(
                observer => source.Subscribe(
                    x =>
                    {
                        bool match;
                        try
                        {
                            match = condition(x);
                        }
                        catch (Exception e)
                        {
                            observer.OnError(e);
                            return;
                        }

                        observer.OnNext(x);
                        if (match)
                            observer.OnCompleted();
                    },
                    observer.OnError,
                    observer.OnCompleted));
        }

        [NotNull]
        public static IObservable<T> RetryWithDelay<T, TException>([NotNull] this IObservable<T> source, int retryCount,
            TimeSpan delay, CancellationToken token)
            where TException : Exception
        {
            if (source == null)
                throw new ArgumentNullException("source");

            if (retryCount < 0)
                throw new ArgumentOutOfRangeException("retryCount", retryCount, "retryCount must be nonnegative");

            if (delay < TimeSpan.Zero)
                throw new ArgumentOutOfRangeException("delay", delay, "delay must be nonnegative");

            if (retryCount == 0)
                return Observable.Empty<T>();

            if (retryCount == 1)
                return source;

            return
                source.Catch<T, TException>(
                    exception =>
                        {
                            if (!token.IsCancellationRequested)
                                return Observable
                                    .Timer(delay)
                                    .SelectMany(_ => source.RetryWithDelay<T, TException>(retryCount - 1, delay, token));
                            throw exception.PrepareForRethrow();
                        });
        }

        [NotNull]
        public static IObservable<T> RetryWithDelay<T, TException>([NotNull] this IObservable<T> source, int retryCount,
            TimeSpan delay)
            where TException : Exception
        {
            return RetryWithDelay<T, TException>(source, retryCount, delay, CancellationToken.None);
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
            return Disposable.Create(() =>
            {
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
