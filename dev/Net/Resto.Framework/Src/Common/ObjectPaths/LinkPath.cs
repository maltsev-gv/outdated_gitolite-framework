using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Windows;
using JetBrains.Annotations;
using System.Linq;

namespace Resto.Framework.Common.ObjectPaths
{
    public static partial class ObjectPath
    {
        private abstract class LinkPath : Path, IChainPathItem
        {
            #region Fields
            private int trackingObjectCounter;

            private readonly CountingMultiDictionary<DependencyObject, DependencyObject> childToParentObjects =
                new CountingMultiDictionary<DependencyObject, DependencyObject>();

            private LinkPath parent;
            private readonly HashSet<LinkPath> children = new HashSet<LinkPath>();
            #endregion

            #region Props
            protected internal sealed override Path Root
            {
                get { return this; }
            }

            private bool HasParent
            {
                get { return parent != null; }
            }

            protected bool HasChildren
            {
                get { return children.Count > 0; }
            }
            #endregion

            #region Public Methods
            public sealed override Path Combine<T>([NotNull] Func<T, INotifyCollectionChanged> collectionAccessor)
            {
                return CombineWith(new DependencyObjectToINotifyCollectionChangedPath<T>(collectionAccessor));
            }

            public sealed override Path Combine([NotNull] DependencyProperty dependencyProperty)
            {
                return CombineWith(new DependencyObjectToDependencyPropertyPath(dependencyProperty));
            }

            public sealed override Path Combine<T>([NotNull] Func<T, object> objectAccessor)
            {
                return CombineWith(new DependencyObjectToDependencyObjectPath<T>(objectAccessor));
            }

            public override void StartTrackingChanges([NotNull] DependencyObject dependencyObject)
            {
                if (dependencyObject == null)
                    throw new ArgumentNullException("dependencyObject");


                trackingObjectCounter++;

                SubscribeForChanges(dependencyObject);

                if (HasChildren)
                    NotifyChildrenForStartTrackingChanges(dependencyObject);
            }

            public override void StopTrackingChanges([NotNull] DependencyObject dependencyObject)
            {
                if (dependencyObject == null)
                    throw new ArgumentNullException("dependencyObject");


                if (HasChildren)
                    NotifyChildrenForStopTrackingChanges(dependencyObject);

                UnsubscribeFromChanges(dependencyObject);

                trackingObjectCounter--;
                Debug.Assert(trackingObjectCounter >= 0);
            }
            #endregion

            #region Methods
            private Path CombineWith([NotNull] LinkPath linkPath)
            {
                return new ChainPath(this, linkPath);
            }

            protected internal override IEnumerable<Path> GetLinkPaths()
            {
                return this.AsSequence<Path>();
            }

            protected abstract void NotifyChildrenForStartTrackingChanges([NotNull] DependencyObject dependencyObject);

            protected abstract void NotifyChildrenForStopTrackingChanges([NotNull] DependencyObject dependencyObject);

            protected abstract void SubscribeForChanges([NotNull] DependencyObject dependencyObject);

            protected abstract void UnsubscribeFromChanges([NotNull] DependencyObject dependencyObject);

            protected void StartChildTrackingChanges([NotNull] DependencyObject dependencyObject,
                                                     [NotNull] DependencyObject childObject, int childToParentRelationsCount)
            {
                Debug.Assert(dependencyObject != null);
                Debug.Assert(childObject != null);
                Debug.Assert(childToParentRelationsCount > 0);

                if (childToParentObjects.Add(childObject, dependencyObject, childToParentRelationsCount) == childToParentRelationsCount)
                {
                    foreach (var linkPath in children)
                    {
                        linkPath.StartTrackingChanges(childObject);
                    }
                }
            }

            protected int StopChildTrackingChanges([NotNull] DependencyObject dependencyObject,
                                                   [NotNull] DependencyObject childObject, bool removeAllChildToParentRelations)
            {
                Debug.Assert(dependencyObject != null);
                Debug.Assert(childObject != null);

                int relationsCount;
                if (removeAllChildToParentRelations)
                {
                    relationsCount = childToParentObjects.ValuesCount(childObject, dependencyObject);
                    if (relationsCount == 0)
                        throw new InvalidOperationException();
                }
                else
                {
                    relationsCount = 1;
                }

                if (childToParentObjects.Remove(childObject, dependencyObject, relationsCount) == 0)
                {
                    foreach (var linkPath in children)
                    {
                        linkPath.StopTrackingChanges(childObject);
                    }
                }

                return relationsCount;
            }

            protected sealed override void OnPathDataChanged([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                foreach (var o in GetRootObjectsFor(dependencyObject.AsSequence()).ToList())
                {
                    base.OnPathDataChanged(o);
                }
            }

            protected IEnumerable<DependencyObject> GetRootObjectsFor([NotNull] IEnumerable<DependencyObject> dependencyObjects)
            {
                Debug.Assert(dependencyObjects != null);

                return HasParent
                    ? parent.GetRootObjectsFor(dependencyObjects.SelectMany(o => parent.childToParentObjects.Get(o)).Distinct())
                    : dependencyObjects;
            }
            #endregion

            #region IChainPathItem Implementation
            void IChainPathItem.AddChild(LinkPath path)
            {
                children.Add(path);
                path.parent = this;
            }

            LinkPath IChainPathItem.Root
            {
                get { return this; }
            }
            #endregion
        }
    }
}
