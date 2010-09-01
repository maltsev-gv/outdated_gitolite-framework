using System;
using System.Collections.Generic;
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


            objectToHandlers.AddOne(dependencyObject, propertyChangedCallback);
        }

        public virtual void RemoveValueChanged([NotNull] DependencyObject dependencyObject, [NotNull] PropertyChangedCallback propertyChangedCallback)
        {
            if (dependencyObject == null)
                throw new ArgumentNullException("dependencyObject");
            if (propertyChangedCallback == null)
                throw new ArgumentNullException("propertyChangedCallback");


            objectToHandlers.RemoveOne(dependencyObject, propertyChangedCallback);
        }

        protected IList<PropertyChangedCallback> GetHandlersFor(DependencyObject dependencyObject)
        {
            return objectToHandlers.Get(dependencyObject);
        }

        protected bool HasSubscribers()
        {
            return objectToHandlers.Count > 0;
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
