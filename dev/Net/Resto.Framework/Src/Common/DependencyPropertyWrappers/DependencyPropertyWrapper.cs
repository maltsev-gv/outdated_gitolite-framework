using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Windows;
using JetBrains.Annotations;

namespace Resto.Framework.Common.DependencyPropertyWrappers
{
    public static class DependencyPropertyWrapper
    {
        #region Static Fields
        private static readonly ReaderWriterLockSlim cacheLock = new ReaderWriterLockSlim();
        private static readonly Dictionary<DependencyProperty, IDependencyPropertyWrapper> wrappers =
            new Dictionary<DependencyProperty, IDependencyPropertyWrapper>();
        #endregion

        #region Static Methods
        public static IDependencyPropertyWrapper GetWrapperFor([NotNull] DependencyProperty dependencyProperty)
        {
            if (dependencyProperty == null)
                throw new ArgumentNullException("dependencyProperty");

            IDependencyPropertyWrapper wrapper;

            cacheLock.EnterReadLock();
            var exists = wrappers.TryGetValue(dependencyProperty, out wrapper);
            cacheLock.ExitReadLock();

            if (exists)
                return wrapper;

            wrapper = CreateWrapper(dependencyProperty);

            cacheLock.EnterWriteLock();
            if (!wrappers.ContainsKey(dependencyProperty))
                wrappers.Add(dependencyProperty, wrapper);
            else
                wrapper = wrappers[dependencyProperty];
            cacheLock.ExitWriteLock();

            return wrapper;
        }

        private static IDependencyPropertyWrapper CreateWrapper(DependencyProperty dependencyProperty)
        {
            return dependencyProperty.GetMetadata(dependencyProperty.OwnerType) is HandleChangesPropertyMetadata
                       ? (IDependencyPropertyWrapper)new DependencyPropertyWrapperForPropertyWithHandleChangesPropertyMetadata(dependencyProperty)
                       : new DependencyPropertyWrapperForPropertyWithRegularMetadata(dependencyProperty);
        }
        #endregion

        #region Inner Classes
        private sealed class DependencyPropertyWrapperForPropertyWithRegularMetadata : DependencyPropertyWrapperBase
        {
            #region Fields
            private readonly DependencyPropertyDescriptor descriptor;
            private readonly CountingHashSet<DependencyObject> objectCounters = new CountingHashSet<DependencyObject>();
            private readonly Dictionary<DependencyObject, object> propertyValues = new Dictionary<DependencyObject, object>(); 
            #endregion

            #region Ctor
            internal DependencyPropertyWrapperForPropertyWithRegularMetadata([NotNull] DependencyProperty dependencyProperty)
                : base(dependencyProperty)
            {
                descriptor = DependencyPropertyDescriptor.FromProperty(dependencyProperty, dependencyProperty.OwnerType);

                if (descriptor == null)
                {
                    throw new ArgumentException(
                        string.Format("Dependency property '{0}' зарегистрирован с использованием стандартного типа метаданных, но для него не определена обёртка в виде доступного (public) свойства. Определите обёртку, либо воспользуйтесь метаданными типа 'HandleChangesPropertyMetadata'.",
                            dependencyProperty),
                        "dependencyProperty");
                }
            }
            #endregion

            #region Methods
            public override void AddValueChanged([NotNull] DependencyObject dependencyObject,
                                                 [NotNull] PropertyChangedCallback propertyChangedCallback)
            {
                base.AddValueChanged(dependencyObject, propertyChangedCallback);

                if (objectCounters.AddOne(dependencyObject) == 1)
                {
                    propertyValues.Add(dependencyObject, dependencyObject.GetValue(Property));
                    descriptor.AddValueChanged(dependencyObject, Handler);
                }
            }

            public override void RemoveValueChanged([NotNull] DependencyObject dependencyObject,
                                                    [NotNull] PropertyChangedCallback propertyChangedCallback)
            {
                base.RemoveValueChanged(dependencyObject, propertyChangedCallback);

                if (objectCounters.RemoveOne(dependencyObject) == 0)
                {
                    descriptor.RemoveValueChanged(dependencyObject, Handler);
                    propertyValues.Remove(dependencyObject);
                }
            }

            private void Handler(object o, EventArgs e)
            {
                var dependencyObject = (DependencyObject)o;

                var handlers = GetHandlersFor(dependencyObject);

                if (handlers.Count == 0)
                    return;

                var oldValue = propertyValues[dependencyObject];
                var newValue = dependencyObject.GetValue(Property);
                propertyValues[dependencyObject] = newValue;

                var args = new DependencyPropertyChangedEventArgs(Property, oldValue, newValue);

                foreach (var handler in handlers)
                {
                    handler(dependencyObject, args);
                }
            }
            #endregion
        }

        private sealed class DependencyPropertyWrapperForPropertyWithHandleChangesPropertyMetadata : DependencyPropertyWrapperBase
        {
            #region Fields
            private IDisposable subscription;
            #endregion
            
            #region Ctor
            internal DependencyPropertyWrapperForPropertyWithHandleChangesPropertyMetadata([NotNull] DependencyProperty dependencyProperty)
                : base(dependencyProperty)
            { }
            #endregion

            #region Methods
            public override void AddValueChanged([NotNull] DependencyObject dependencyObject,
                                                 [NotNull] PropertyChangedCallback propertyChangedCallback)
            {
                var firstSubscribe = !HasSubscribers();

                base.AddValueChanged(dependencyObject, propertyChangedCallback);

                if (firstSubscribe)
                    subscription = HandleChangesPropertyMetadata.Subscribe(Property, Property.OwnerType, Handler);
            }

            public override void RemoveValueChanged([NotNull] DependencyObject dependencyObject,
                                                    [NotNull] PropertyChangedCallback propertyChangedCallback)
            {
                base.RemoveValueChanged(dependencyObject, propertyChangedCallback);

                if (!HasSubscribers())
                    subscription.Dispose();
            }

            private void Handler(object sender, DependencyPropertyChangedEventArgs args)
            {
                var dependencyObject = (DependencyObject)sender;

                var handlers = GetHandlersFor(dependencyObject);

                foreach (var handler in handlers)
                {
                    handler(dependencyObject, args);
                }
            }
            #endregion
        }
        #endregion
    }
}
