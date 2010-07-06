using System;
using System.Diagnostics;
using System.Windows;
using JetBrains.Annotations;

namespace Resto.Framework.Common.ObjectPaths
{
    public static partial class ObjectPath
    {
        private sealed class DependencyObjectToDependencyObjectPath<T> : LinkPath
        {
            private const string VALUE_IS_NOT_DEPENDENCY_OBJECT =
                "Value returned by object accessor is not dependency object.";

            #region Fields
            private readonly Func<T, object> objectAccessor;

            private readonly CountingDictionary<DependencyObject, DependencyObject> parentToChild =
                new CountingDictionary<DependencyObject, DependencyObject>();
            #endregion

            #region Ctor
            internal DependencyObjectToDependencyObjectPath([NotNull] Func<T, object> objectAccessor)
            {
                if (objectAccessor == null)
                    throw new ArgumentNullException("objectAccessor");

                this.objectAccessor = objectAccessor;
            }
            #endregion

            #region Methods
            protected override void SubscribeForChanges([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                if (!HasChildren)
                    throw new InvalidOperationException("Path too short. This path must be combined with path to dependency property or collection that support INotifyCollectionChanged interface.");

                parentToChild.AddOne(dependencyObject, GetChildObject(dependencyObject));
            }

            protected override void UnsubscribeFromChanges([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                if (!parentToChild.ContainsKey(dependencyObject))
                    throw new ArgumentException("Tracking changes for child of dependencyObject has not been started.", "dependencyObject");


                Debug.Assert(ReferenceEquals(parentToChild.Get(dependencyObject), GetChildObject(dependencyObject)),
                    "Object accessor returned invalid object",
                    "Object accessor must return same object beetwen SubscribeForChanges and UnsubscribeFromChanges methods call.");

                parentToChild.RemoveOne(dependencyObject);
            }

            protected override void NotifyChildrenForStartTrackingChanges([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);
                Debug.Assert(parentToChild.ContainsKey(dependencyObject));

                var valueWithCount = parentToChild[dependencyObject];
                if (valueWithCount.Count == 1)                
                    StartChildTrackingChanges(dependencyObject, valueWithCount.Value, 1);
            }

            protected override void NotifyChildrenForStopTrackingChanges([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);
                Debug.Assert(parentToChild.ContainsKey(dependencyObject));

                var valueWithCount = parentToChild[dependencyObject];
                if (valueWithCount.Count == 1)
                    StopChildTrackingChanges(dependencyObject, valueWithCount.Value, false);
            }

            private DependencyObject GetChildObject([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                T obj;
                try
                {
                    obj = (T)(object)dependencyObject;
                }
                catch (InvalidCastException castException)
                {
                    throw new Exception(string.Format("Cannot convert dependencyObject to type '{0}'.", typeof(T)),
                                        castException);
                }

                var childObject = objectAccessor(obj);

                if (childObject == null)
                    throw new Exception("Object accessor return null.");

                DependencyObject childDependencyObject;
                try
                {
                    childDependencyObject = (DependencyObject)childObject;
                }
                catch (InvalidCastException castException)
                {
                    throw new Exception(VALUE_IS_NOT_DEPENDENCY_OBJECT, castException);
                }

                return childDependencyObject;
            }
            #endregion
        }
    }
}