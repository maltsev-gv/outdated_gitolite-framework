using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using JetBrains.Annotations;
using Resto.Framework.Common.DependencyPropertyWrappers;

namespace Resto.Framework.Common.ObjectPaths
{
    public static partial class ObjectPath
    {
        private sealed class DependencyObjectToDependencyPropertyPathItem : PathItem
        {
            private const string ValueIsNotDependencyObject =
                "Value of dependency property is not dependency object. Path too long. Some of 'Combine()' method call was invalid.";

            #region Fields
            private readonly DependencyProperty dependencyProperty;
            private readonly IDependencyPropertyWrapper dependencyPropertyWrapper;
            private readonly PropertyChangedCallback propertyChangedCallback;
            #endregion

            #region Ctor
            internal DependencyObjectToDependencyPropertyPathItem([NotNull] DependencyProperty dependencyProperty) 
            {
                Debug.Assert(dependencyProperty != null);

                this.dependencyProperty = dependencyProperty;
                dependencyPropertyWrapper = DependencyPropertyWrapper.GetWrapperFor(dependencyProperty);
                propertyChangedCallback = PropertyChangedCallback;

                Debug.Assert(dependencyPropertyWrapper != null); // TODO Добавить сообщение
            }
            #endregion

            #region Methods
            internal override PathItem Clone()
            {
                return new DependencyObjectToDependencyPropertyPathItem(dependencyProperty);
            }

            protected override void SubscribeForChanges([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                dependencyPropertyWrapper.AddValueChanged(dependencyObject, propertyChangedCallback);
            }

            protected override void UnsubscribeFromChanges([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                dependencyPropertyWrapper.RemoveValueChanged(dependencyObject, propertyChangedCallback);
            }

            protected override IEnumerable<DependencyObject> GetChildrenObjects([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);
                Debug.Assert(HasChildren);

                var propValue = GetPropertyValue(dependencyObject);
                return propValue == null ? Enumerable.Empty<DependencyObject>() : propValue.AsSequence();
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
                    throw new Exception(ValueIsNotDependencyObject, castException);
                }
            }

            private void PropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
            {
                if (HasChildren)
                {
                    if (e.OldValue != null)
                    {
                        // Приведение типа безопасно, так как тип значения уже проверялся при подписке
                        StopChildrenTrackingChanges(dependencyObject, (DependencyObject)e.OldValue);
                    }

                    if (e.NewValue != null)
                    {
                        DependencyObject newValue;
                        try
                        {
                            newValue = (DependencyObject)e.NewValue;
                        }
                        catch (InvalidCastException castException)
                        {
                            throw new Exception(ValueIsNotDependencyObject, castException);
                        }

                        StartChildrenTrackingChanges(dependencyObject, newValue);
                    }
                }

                OnDataChanged(dependencyObject.AsSequence());
            }
            #endregion

            #region Equility Members
            public override bool Equals(object obj)
            {
                if (ReferenceEquals(null, obj))
                    return false;
                if (ReferenceEquals(this, obj))
                    return true;
                if (obj.GetType() != typeof(DependencyObjectToDependencyPropertyPathItem))
                    return false;
                return Equals(((DependencyObjectToDependencyPropertyPathItem)obj).dependencyProperty, dependencyProperty);
            }

            public override int GetHashCode()
            {
                return dependencyProperty.GetHashCode();
            }
            #endregion
        }
    }
}