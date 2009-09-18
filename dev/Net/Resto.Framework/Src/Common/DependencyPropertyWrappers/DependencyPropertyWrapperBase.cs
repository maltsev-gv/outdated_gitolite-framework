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

        private readonly Dictionary<DependencyObject, PropertyChangedCallback> objectToHandler =
                new Dictionary<DependencyObject, PropertyChangedCallback>();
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
            if (objectToHandler.ContainsKey(dependencyObject))
                objectToHandler[dependencyObject] += propertyChangedCallback;
            else
                objectToHandler.Add(dependencyObject, propertyChangedCallback);
            mapLock.ExitWriteLock();
        }

        public virtual void RemoveValueChanged([NotNull] DependencyObject dependencyObject, [NotNull] PropertyChangedCallback propertyChangedCallback)
        {
            if (dependencyObject == null)
                throw new ArgumentNullException("dependencyObject");
            if (propertyChangedCallback == null)
                throw new ArgumentNullException("propertyChangedCallback");


            mapLock.EnterWriteLock();
            objectToHandler[dependencyObject] -= propertyChangedCallback;
            if (objectToHandler[dependencyObject] == null)
                objectToHandler.Remove(dependencyObject);
            mapLock.ExitWriteLock();
        }

        protected PropertyChangedCallback GetHandlerFor(DependencyObject dependencyObject)
        {
            PropertyChangedCallback callback;

            mapLock.EnterReadLock();
            objectToHandler.TryGetValue(dependencyObject, out callback);
            mapLock.ExitReadLock();

            return callback;
        }

        protected bool HasSubscribers()
        {
            mapLock.EnterReadLock();
            var hasSubscribers = objectToHandler.Count > 0;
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
