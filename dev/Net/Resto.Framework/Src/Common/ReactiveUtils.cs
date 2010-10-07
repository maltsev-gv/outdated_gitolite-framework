using System;
using System.Collections.Generic;
using System.Linq;

namespace Resto.Framework.Common
{
    public sealed class SimpleObservable<T> : IObservable<T>
    {
        private readonly List<IObserver<T>> observers = new List<IObserver<T>>();
        private readonly object lockObject = new object();

        private readonly IObservable<T> observable;

        public SimpleObservable()
        {
            observable = Observable.Create<T>(observer =>
            {
                lock (lockObject)
                    observers.Add(observer);

                return () =>
                {
                    lock (lockObject)
                        observers.Remove(observer);
                };
            });
        }

        public IDisposable Subscribe(IObserver<T> observer)
        {
            return observable.Subscribe(observer);
        }

        public void Next(T value)
        {
            Generate(observer => observer.OnNext(value));
        }

        public void Completed()
        {
            Generate(observer => observer.OnCompleted());
        }

        public void Error(Exception exception)
        {
            Generate(observer => observer.OnError(exception));
        }

        private void Generate(Action<IObserver<T>> action)
        {
            List<IObserver<T>> copy;
            lock (lockObject)
            {
                if (observers.Count == 0)
                    return;

                copy = observers.ToList();
            }

            foreach (var observer in copy)
                action(observer);
        }
    }
}
