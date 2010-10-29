using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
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
        private class SerializableObservableWithFeedback<T> : IObservable<T> where T : class, ISerializable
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
        private class SerializableObserverWithFeedback<T> : IObserver<T> where T : class, ISerializable
        {
            private readonly RemotableForeverObserverWithFeedback<T> remotableObserver;

            public SerializableObserverWithFeedback(IObserver<T> observer)
            {
                remotableObserver = new RemotableForeverObserverWithFeedback<T>(observer);
            }

            public void OnNext(T value)
            {
                var rf = remotableObserver.OnNext(value);
                rf.Deserialize(value);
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

        private sealed class RemotableForeverObserverWithFeedback<T> : MarshalByRefObject where T : class, ISerializable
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

            public Reference OnNext(T value)
            {
                underlyingObserver.OnNext(value);
                return new Reference(value);
            }
        }

        // В .Net Remoting есть механизм суррогатов (ISerializationSurrogate)
        // Возможно более правильным будет использовать его
        [Serializable]
        private sealed class Reference : ISerializable
        {
            private static readonly Type[] CtorParams;
            private static readonly ThreadSafeCache<Type, ConstructorInfo> CtorCache;

            static Reference()
            {
                CtorParams = new[] { typeof(SerializationInfo), typeof(StreamingContext) };
                CtorCache = new ThreadSafeCache<Type, ConstructorInfo>(t => t.GetConstructor(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance, null, CallingConventions.Any, CtorParams, null));
            }

            private readonly SerializationInfo si;
            private readonly StreamingContext ctx;
            private readonly ISerializable value;

            public Reference(ISerializable value)
            {
                this.value = value;
            }

            private Reference(SerializationInfo info, StreamingContext context)
            {
                si = info;
                ctx = context;
            }

            public void Deserialize(object v)
            {
                if (si == null)
                    return;

                var ctor = CtorCache[v.GetType()];
                ctor.Invoke(v, new object[] { si, ctx });
            }

            [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
            public void GetObjectData(SerializationInfo info, StreamingContext context)
            {
                value.GetObjectData(info, context);
            }
        }
    }
}
