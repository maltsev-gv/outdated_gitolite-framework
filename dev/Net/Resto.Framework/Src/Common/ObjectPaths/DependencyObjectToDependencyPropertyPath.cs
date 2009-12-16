using System;
using System.Diagnostics;
using System.Windows;
using JetBrains.Annotations;
using Resto.Framework.Common.DependencyPropertyWrappers;

namespace Resto.Framework.Common.ObjectPaths
{
    public static partial class ObjectPath
    {
        private sealed class DependencyObjectToDependencyPropertyPath : LinkPath
        {
            private const string VALUE_IS_NOT_DEPENDENCY_OBJECT =
                "Value of dependency property is not dependency object. Path too long. Some of 'Combine()' method call was invalid.";

            #region Fields
            private readonly DependencyProperty dependencyProperty;
            private readonly IDependencyPropertyWrapper dependencyPropertyWrapper;
            #endregion

            #region Ctor
            internal DependencyObjectToDependencyPropertyPath([NotNull] DependencyProperty dependencyProperty)
            {
                if (dependencyProperty == null)
                    throw new ArgumentNullException("dependencyProperty");

                this.dependencyProperty = dependencyProperty;
                dependencyPropertyWrapper = DependencyPropertyWrapper.GetWrapperFor(dependencyProperty);
            }
            #endregion

            #region Methods
            protected override void SubscribeForChanges([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                dependencyPropertyWrapper.AddValueChanged(dependencyObject, PropertyChangedCallback);
            }

            protected override void UnsubscribeFromChanges([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                dependencyPropertyWrapper.RemoveValueChanged(dependencyObject, PropertyChangedCallback);
            }

            protected override void NotifyChildrenForStartTrackingChanges([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                var propertyValue = GetPropertyValue(dependencyObject);

                if (propertyValue != null)
                    StartChildTrackingChanges(dependencyObject, propertyValue);
            }

            protected override void NotifyChildrenForStopTrackingChanges([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                var propertyValue = GetPropertyValue(dependencyObject);

                if (propertyValue != null)
                    StopChildTrackingChanges(dependencyObject, propertyValue);
            }

            private DependencyObject GetPropertyValue([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                var propertyValue = dependencyObject.GetValue(dependencyProperty);

                if (propertyValue == null)
                    return null;

                try
                {
                    return (DependencyObject)propertyValue;
                }
                catch (InvalidCastException castException)
                {
                    throw new Exception(VALUE_IS_NOT_DEPENDENCY_OBJECT, castException);
                }
            }

            private void PropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
            {
                if (HasChildren)
                {
                    if (e.OldValue != null)
                        StopChildTrackingChanges(dependencyObject, (DependencyObject)e.OldValue);
                            // Приведение типа безопасно, так как тип значения уже проверялся при подписке

                    if (e.NewValue != null)
                    {
                        try
                        {
                            StartChildTrackingChanges(dependencyObject, (DependencyObject)e.NewValue);
                        }
                        catch (InvalidCastException castException)
                        {
                            throw new Exception(VALUE_IS_NOT_DEPENDENCY_OBJECT, castException);
                        }
                    }
                }

                OnPathDataChanged(dependencyObject);
            }
            #endregion
        }
    }
}