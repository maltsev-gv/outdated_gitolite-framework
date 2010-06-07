using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows;
using JetBrains.Annotations;

namespace Resto.Framework.Common.DependencyPropertyWrappers
{
    internal abstract class DependencyPropertyWrapperBase : IDependencyPropertyWrapper
    {
        #region Fields
        private readonly DependencyProperty property;

        private readonly CountingMultiDictionary<DependencyObject, PropertyChangedCallback> objectToHandlers =
                new CountingMultiDictionary<DependencyObject, PropertyChangedCallback>();
        private readonly ReaderWriterLockSlim mapLock = new ReaderWriterLockSlim();
        #endregion

        #region Ctor
        protected DependencyPropertyWrapperBase([NotNull] DependencyProperty dependencyProperty)
        {
            property = dependencyProperty;
        }
        #endregion

        #region Props
        protected DependencyProperty Property
        {
            get { return property; }
        }
        #endregion

        #region Methods
        public virtual void AddValueChanged([NotNull] DependencyObject dependencyObject, [NotNull] PropertyChangedCallback propertyChangedCallback)
        {
            if (dependencyObject == null)
                throw new ArgumentNullException("dependencyObject");
            if (propertyChangedCallback == null)
                throw new ArgumentNullException("propertyChangedCallback");


            mapLock.EnterWriteLock();
            objectToHandlers.AddOne(dependencyObject, propertyChangedCallback);
            mapLock.ExitWriteLock();
        }

        public virtual void RemoveValueChanged([NotNull] DependencyObject dependencyObject, [NotNull] PropertyChangedCallback propertyChangedCallback)
        {
            if (dependencyObject == null)
                throw new ArgumentNullException("dependencyObject");
            if (propertyChangedCallback == null)
                throw new ArgumentNullException("propertyChangedCallback");


            mapLock.EnterWriteLock();
            objectToHandlers.RemoveOne(dependencyObject, propertyChangedCallback);
            mapLock.ExitWriteLock();
        }

        protected IList<PropertyChangedCallback> GetHandlersFor(DependencyObject dependencyObject)
        {
            mapLock.EnterReadLock();
            var callbacks = objectToHandlers.Get(dependencyObject);
            mapLock.ExitReadLock();

            return callbacks;
        }

        protected bool HasSubscribers()
        {
            mapLock.EnterReadLock();
            var hasSubscribers = objectToHandlers.Count > 0;
            mapLock.ExitReadLock();

            return hasSubscribers;
        }
        #endregion

        #region Methods Override
        public override string ToString()
        {
            return string.Format("DependencyPropertyWrapper for '{0}'", property);
        }
        #endregion
    }
}
