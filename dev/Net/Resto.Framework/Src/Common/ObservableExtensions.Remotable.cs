using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resto.Framework.Common
{
    partial class ObservableExtensions
    {       
        [Serializable]
        private class SerializableObservable<T> : IObservable<T>
        {
            private readonly RemotableForeverObservable<T> remotableObservable;

            public SerializableObservable(RemotableForeverObservable<T> remotableObservable)
            {
                this.remotableObservable = remotableObservable;
            }

            public IDisposable Subscribe(IObserver<T> observer)
            {
                return remotableObservable.Subscribe(new RemotableForeverObserver<T>(observer));
            }
        }

        [Serializable]
        private class SerializableObservableWithFeedback<T> : IObservable<T>
        {
            private readonly RemotableForeverObservable<T> remotableObservable;

            public SerializableObservableWithFeedback(RemotableForeverObservable<T> remotableObservable)
            {
                this.remotableObservable = remotableObservable;
            }

            public IDisposable Subscribe(IObserver<T> observer)
            {
                return remotableObservable.Subscribe(new SerializableObserverWithFeedback<T>(observer));
            }
        }

        [Serializable]
        private class SerializableObserverWithFeedback<T> : IObserver<T>
        {
            private readonly RemotableForeverObserverWithFeedback<T> remotableObserver;

            public SerializableObserverWithFeedback(IObserver<T> observer)
            {
                remotableObserver = new RemotableForeverObserverWithFeedback<T>(observer);
            }

            public void OnNext(T value)
            {
                remotableObserver.OnNext(ref value);
            }

            public void OnError(Exception exception)
            {
                remotableObserver.OnError(exception);
            }

            public void OnCompleted()
            {
                remotableObserver.OnCompleted();
            }
        }

        private sealed class RemotableForeverObservable<T> : MarshalByRefObject, IObservable<T>
        {
            private readonly IObservable<T> underlyingObservable;

            public RemotableForeverObservable(IObservable<T> underlyingObservable)
            {
                this.underlyingObservable = underlyingObservable;
            }

            public override object InitializeLifetimeService()
            {
                return null;
            }

            public IDisposable Subscribe(IObserver<T> observer)
            {
                return new RemotableSubscription(underlyingObservable.Subscribe(observer));
            }

            private sealed class RemotableSubscription : MarshalByRefObject, IDisposable
            {
                private readonly IDisposable underlyingSubscription;


                public override object InitializeLifetimeService()
                {
                    return null;
                }

                public RemotableSubscription(IDisposable underlyingSubscription)
                {
                    this.underlyingSubscription = underlyingSubscription;
                }

                public void Dispose()
                {
                    underlyingSubscription.Dispose();
                }
            }
        }

        private sealed class RemotableForeverObserver<T> : MarshalByRefObject, IObserver<T>
        {
            private readonly IObserver<T> underlyingObserver;

            public RemotableForeverObserver(IObserver<T> underlyingObserver)
            {
                this.underlyingObserver = underlyingObserver;
            }

            public override object InitializeLifetimeService()
            {
                return null;
            }

            public void OnCompleted()
            {
                underlyingObserver.OnCompleted();
            }

            public void OnError(Exception exception)
            {
                underlyingObserver.OnError(exception);
            }

            public void OnNext(T value)
            {
                underlyingObserver.OnNext(value);
            }
        }

        private sealed class RemotableForeverObserverWithFeedback<T> : MarshalByRefObject
        {
            private readonly IObserver<T> underlyingObserver;

            public RemotableForeverObserverWithFeedback(IObserver<T> underlyingObserver)
            {
                this.underlyingObserver = underlyingObserver;
            }

            public override object InitializeLifetimeService()
            {
                return null;
            }

            public void OnCompleted()
            {
                underlyingObserver.OnCompleted();
            }

            public void OnError(Exception exception)
            {
                underlyingObserver.OnError(exception);
            }

            public void OnNext(ref T value)
            {
                underlyingObserver.OnNext(value);
            }
        }
    }
}
