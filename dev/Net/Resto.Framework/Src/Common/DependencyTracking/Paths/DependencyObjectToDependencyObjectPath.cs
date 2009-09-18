using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using JetBrains.Annotations;

namespace Resto.Framework.Common.DependencyTracking.Paths
{
    public static partial class Path
    {
        private sealed class DependencyObjectToDependencyObjectPath<T> : BasePath
        {
            private const string VALUE_IS_NOT_DEPENDENCY_OBJECT =
                "Value returned by object accessor is not dependency object.";

            #region Fields
            private readonly Func<T, object> objectAccessor;

            private readonly Dictionary<DependencyObject, DependencyObject> parentToChild =
                new Dictionary<DependencyObject, DependencyObject>();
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

                if (!HasChild)
                    throw new InvalidOperationException("Path too short. This path must be combined with path to dependency property or collection that support INotifyCollectionChanged interface.");
                if (parentToChild.ContainsKey(dependencyObject))
                    throw new ArgumentException("Tracking changes for child of dependencyObject already started.",
                        "dependencyObject");

                parentToChild.Add(dependencyObject, GetChildObject(dependencyObject));
            }

            protected override void UnsubscribeFromChanges([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                if (!parentToChild.ContainsKey(dependencyObject))
                    throw new ArgumentException("Tracking changes for child of dependencyObject has not been started.",
                        "dependencyObject");


                Debug.Assert(parentToChild[dependencyObject] == GetChildObject(dependencyObject),
                    "Object accessor returned invalid object",
                    "Object accessor must return same object beetwen SubscribeForChanges and UnsubscribeFromChanges methods call.");

                parentToChild.Remove(dependencyObject);
            }

            protected override void NotifyChildForStartTrackingChanges(DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);
                Debug.Assert(parentToChild.ContainsKey(dependencyObject));

                StartChildTrackingChanges(dependencyObject, parentToChild[dependencyObject]);
            }

            protected override void NotifyChildForStopTrackingtChanges(DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);
                Debug.Assert(parentToChild.ContainsKey(dependencyObject));

                StopChildTrackingChanges(dependencyObject, parentToChild[dependencyObject]);
            }

            private DependencyObject GetChildObject([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                T obj;
                try
                {
                    obj = (T)((object)dependencyObject);
                }
                catch (InvalidCastException castException)
                {
                    throw new Exception(string.Format("Cannot convert dependencyObject to type '{0}'.", typeof(T)),
                                        castException);
                }

                var childObject = objectAccessor(obj);

                if (childObject == null)
                    throw new Exception("Object accessor return null.");

                DependencyObject childDependencObject;
                try
                {
                    childDependencObject = (DependencyObject)childObject;
                }
                catch (InvalidCastException castException)
                {
                    throw new Exception(VALUE_IS_NOT_DEPENDENCY_OBJECT, castException);
                }

                return childDependencObject;
            }
            #endregion
        }
    }
}