using System;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Windows;
using JetBrains.Annotations;
using Wintellect.PowerCollections;

namespace Resto.Framework.Common.DependencyTracking.Paths
{
    internal delegate void PathDataChangedHandler(DependencyObject dependencyObject, Path.BasePath path);

    public static partial class Path
    {
        public abstract class BasePath
        {
            #region Fields
            private int trackingObjectCounter;

            private BasePath parent;
            private BasePath child;

            private readonly MultiDictionary<DependencyObject, DependencyObject> childToParentObject =
                new MultiDictionary<DependencyObject, DependencyObject>(false);

            private PathDataChangedHandler dataChangedHandler;
            #endregion

            #region Props
            private BasePath Parent
            {
                [DebuggerStepThrough]
                get { return parent; }
            }

            private bool HasParent
            {
                [DebuggerStepThrough]
                get { return parent != null; }
            }

            private BasePath Child
            {
                [DebuggerStepThrough]
                get { return child; }
            }

            protected bool HasChild
            {
                [DebuggerStepThrough]
                get { return child != null; }
            }
            #endregion

            #region Methods
            public BasePath Combine([NotNull] DependencyProperty dependencyProperty)
            {
                if (dependencyProperty == null)
                    throw new ArgumentNullException("dependencyProperty");
                if (HasParent)
                    throw new InvalidOperationException("Combine method must be called against root of path.");

                return Combine(new DependencyObjectToDependencyPropertyPath(dependencyProperty));
            }

            public BasePath Combine<T>([NotNull] Func<T, INotifyCollectionChanged> collectionAccessor)
            {
                if (collectionAccessor == null)
                    throw new ArgumentNullException("collectionAccessor");
                if (HasParent)
                    throw new InvalidOperationException("Combine method must be called against root of path.");

                return Combine(new DependencyObjectToINotifyCollectionChangedPath<T>(collectionAccessor));
            }

            private BasePath Combine([NotNull] BasePath path)
            {
                Debug.Assert(path != null);

                if (trackingObjectCounter != 0)
                    throw new InvalidOperationException("Path cannot be changed while at least one object is tracked.");

                if (HasChild)
                {
                    Child.Combine(path);
                }
                else
                {
                    child = path;
                    path.parent = this;
                }

                return this;
            }

            public void StartTrackingChanges([NotNull] DependencyObject dependencyObject)
            {
                if (dependencyObject == null)
                    throw new ArgumentNullException("dependencyObject");

                trackingObjectCounter++;

                SubscribeForChanges(dependencyObject);

                if (HasChild)
                    NotifyChildForStartTrackingChanges(dependencyObject);
            }

            public void StopTrackingChanges([NotNull] DependencyObject dependencyObject)
            {
                if (dependencyObject == null)
                    throw new ArgumentNullException("dependencyObject");

                if (HasChild)
                    NotifyChildForStopTrackingtChanges(dependencyObject);

                UnsubscribeFromChanges(dependencyObject);

                trackingObjectCounter--;
                Debug.Assert(trackingObjectCounter >= 0);
            }

            protected abstract void NotifyChildForStartTrackingChanges([NotNull] DependencyObject dependencyObject);

            protected abstract void NotifyChildForStopTrackingtChanges([NotNull] DependencyObject dependencyObject);

            protected abstract void SubscribeForChanges([NotNull] DependencyObject dependencyObject);

            protected abstract void UnsubscribeFromChanges([NotNull] DependencyObject dependencyObject);

            protected void StartChildTrackingChanges([NotNull] DependencyObject dependencyObject,
                                                     [NotNull] DependencyObject childObject)
            {
                Debug.Assert(childObject != null);

                childToParentObject.Add(childObject, dependencyObject);
                Child.StartTrackingChanges(childObject);
            }

            protected void StopChildTrackingChanges([NotNull] DependencyObject dependencyObject,
                                                    [NotNull] DependencyObject childObject)
            {
                Debug.Assert(childObject != null);

                Child.StopTrackingChanges(childObject);
                childToParentObject.Remove(childObject, dependencyObject);
            }

            protected void OnPathDataChanged([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                if (HasParent)
                {
                    foreach (var parentObject in Parent.childToParentObject[dependencyObject])
                    {
                        Parent.OnPathDataChanged(parentObject);
                    }
                }
                else
                {
                    var handler = dataChangedHandler;
                    if (handler != null)
                        handler(dependencyObject, this);
                }
            }
            #endregion

            #region Events
            internal event PathDataChangedHandler PathDataChanged
            {
                add
                {
                    if (HasParent)
                        throw new InvalidOperationException("PathDataChanged event subscribe method must be called against root of path.");

                    dataChangedHandler += value;
                }

                remove
                {
                    if (HasParent)
                        throw new InvalidOperationException("PathDataChanged event unsubscribe method must be called against root of path.");

                    dataChangedHandler -= value;
                }
            }
            #endregion
        }
    }
}