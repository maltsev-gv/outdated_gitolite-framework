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
            private readonly Dictionary<DependencyObject, int> objectCounters = new Dictionary<DependencyObject, int>();
            private readonly Dictionary<DependencyObject, object> propertyValues = new Dictionary<DependencyObject, object>(); 
            #endregion

            #region Ctor
            internal DependencyPropertyWrapperForPropertyWithRegularMetadata([NotNull] DependencyProperty dependencyProperty)
                : base(dependencyProperty)
            {
                descriptor = DependencyPropertyDescriptor.FromProperty(dependencyProperty, dependencyProperty.OwnerType);
            }
            #endregion

            #region Methods
            public override void AddValueChanged([NotNull] DependencyObject dependencyObject,
                                                 [NotNull] PropertyChangedCallback propertyChangedCallback)
            {
                base.AddValueChanged(dependencyObject, propertyChangedCallback);

                if (objectCounters.ContainsKey(dependencyObject))
                {
                    objectCounters[dependencyObject]++;
                }
                else
                {
                    objectCounters.Add(dependencyObject, 1);
                    propertyValues.Add(dependencyObject, dependencyObject.GetValue(Property));
                }

                descriptor.AddValueChanged(dependencyObject, Handler);
            }

            public override void RemoveValueChanged([NotNull] DependencyObject dependencyObject,
                                                    [NotNull] PropertyChangedCallback propertyChangedCallback)
            {
                base.RemoveValueChanged(dependencyObject, propertyChangedCallback);

                descriptor.RemoveValueChanged(dependencyObject, Handler);

                objectCounters[dependencyObject]--;
                if (objectCounters[dependencyObject] == 0)
                {
                    objectCounters.Remove(dependencyObject);
                    propertyValues.Remove(dependencyObject);
                }
            }

            private void Handler(object o, EventArgs e)
            {
                var dependencyObject = (DependencyObject)o;

                var handler = GetHandlerFor(dependencyObject);

                if (handler == null)
                    return;

                var oldValue = propertyValues[dependencyObject];
                var newValue = dependencyObject.GetValue(Property);
                propertyValues[dependencyObject] = newValue;

                handler(dependencyObject, new DependencyPropertyChangedEventArgs(Property, oldValue, newValue));
            }
            #endregion
        }

        private sealed class DependencyPropertyWrapperForPropertyWithHandleChangesPropertyMetadata : DependencyPropertyWrapperBase
        {
            #region Fields
            private bool subscribed;
            #endregion

            #region Ctor
            internal DependencyPropertyWrapperForPropertyWithHandleChangesPropertyMetadata([NotNull] DependencyProperty dependencyProperty)
                : base(dependencyProperty)
            {}
            #endregion

            #region Methods
            public override void AddValueChanged([NotNull] DependencyObject dependencyObject,
                                                 [NotNull] PropertyChangedCallback propertyChangedCallback)
            {
                base.AddValueChanged(dependencyObject, propertyChangedCallback);

                if (subscribed)
                    return;

                subscribed = true;
                HandleChangesPropertyMetadata.AddPropertyChanged(Property, dependencyObject.DependencyObjectType, Handler);
            }

            public override void RemoveValueChanged([NotNull] DependencyObject dependencyObject,
                                                    [NotNull] PropertyChangedCallback propertyChangedCallback)
            {
                base.RemoveValueChanged(dependencyObject, propertyChangedCallback);

                if (!subscribed || HasSubscribers())
                    return;

                HandleChangesPropertyMetadata.RemovePropertyChanged(Property, dependencyObject.DependencyObjectType, Handler);
                subscribed = false;
            }

            private void Handler(object sender, DependencyPropertyChangedEventArgs args)
            {
                var dependencyObject = (DependencyObject)sender;

                var handler = GetHandlerFor(dependencyObject);

                if (handler != null)
                    handler(dependencyObject, args);
            }
            #endregion
        }
        #endregion
    }
}
