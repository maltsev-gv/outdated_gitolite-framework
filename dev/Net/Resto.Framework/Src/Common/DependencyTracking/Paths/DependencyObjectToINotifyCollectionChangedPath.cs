using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using JetBrains.Annotations;
using Wintellect.PowerCollections;

namespace Resto.Framework.Common.DependencyTracking.Paths
{
    public static partial class Path
    {
        private sealed class DependencyObjectToINotifyCollectionChangedPath<T> : BasePath
        {
            #region Inner Classes
            private sealed class ObjectAndCollectionData
            {
                #region Fields
                private readonly INotifyCollectionChanged collection;
                private readonly DependencyObject dependencyObject;
                private readonly Bag<DependencyObject> collectionItems = new Bag<DependencyObject>();
                #endregion

                #region Ctor
                public ObjectAndCollectionData([NotNull] DependencyObject dependencyObject,
                    [NotNull] INotifyCollectionChanged collection)
                {
                    this.dependencyObject = dependencyObject;
                    this.collection = collection;
                }
                #endregion

                #region Props
                public DependencyObject DependencyObject
                {
                    get { return dependencyObject; }
                }

                public INotifyCollectionChanged Collection
                {
                    get { return collection; }
                }

                public bool ContainsCollectionItems
                {
                    get { return collectionItems.Count > 0; }
                }

                public IEnumerable<DependencyObject> CollectionItems
                {
                    get { return collectionItems; }
                }
                #endregion

                #region Methods
                public void AddCollectionItem([NotNull] DependencyObject item)
                {
                    Debug.Assert(item != null);

                    collectionItems.Add(item);
                }

                public void RemoveCollectionItem([NotNull] DependencyObject item)
                {
                    Debug.Assert(item != null);

                    var exists = collectionItems.Remove(item);
                    Debug.Assert(exists);
                }
                #endregion
            }

            private sealed class ObjectsAndCollectionsData
            {
                #region Fields
                private readonly Dictionary<DependencyObject, ObjectAndCollectionData> objectKeyMap =
                    new Dictionary<DependencyObject, ObjectAndCollectionData>();
                private readonly Dictionary<INotifyCollectionChanged, ObjectAndCollectionData> collectionKeyMap =
                    new Dictionary<INotifyCollectionChanged, ObjectAndCollectionData>();
                #endregion

                #region Props
                public ObjectAndCollectionData this[[NotNull] DependencyObject dependencyObject]
                {
                    get
                    {
                        Debug.Assert(dependencyObject != null);
                        return objectKeyMap[dependencyObject];
                    }
                }

                public ObjectAndCollectionData this[[NotNull] INotifyCollectionChanged collection]
                {
                    get
                    {
                        Debug.Assert(collection != null);
                        return collectionKeyMap[collection];
                    }
                }
                #endregion

                #region Methods
                public bool Contains([NotNull] DependencyObject dependencyObject)
                {
                    Debug.Assert(dependencyObject != null);

                    return objectKeyMap.ContainsKey(dependencyObject);
                }

                public bool Contains([NotNull] INotifyCollectionChanged collection)
                {
                    Debug.Assert(collection != null);

                    return collectionKeyMap.ContainsKey(collection);
                }

                public void Add([NotNull] DependencyObject dependencyObject, [NotNull] INotifyCollectionChanged collection)
                {
                    Debug.Assert(dependencyObject != null);
                    Debug.Assert(collection != null);

                    var data = new ObjectAndCollectionData(dependencyObject, collection);
                    objectKeyMap.Add(dependencyObject, data);
                    collectionKeyMap.Add(collection, data);
                }

                public void Remove([NotNull] DependencyObject dependencyObject)
                {
                    Debug.Assert(dependencyObject != null);

                    collectionKeyMap.Remove(objectKeyMap[dependencyObject].Collection);
                    objectKeyMap.Remove(dependencyObject);
                }
                #endregion
            }
            #endregion

            private const string COLLECTION_ELEMENT_IS_NOT_DEPENDENCY_OBJECT =
                "Value of collection element is not dependency object. Path too long. Some of 'Combine()' method call was invalid.";

            #region Fields
            private readonly Func<T, INotifyCollectionChanged> collectionAccessor;
            private readonly ObjectsAndCollectionsData trackingData = new ObjectsAndCollectionsData();
            #endregion

            #region Ctor
            internal DependencyObjectToINotifyCollectionChangedPath(
                [NotNull] Func<T, INotifyCollectionChanged> collectionAccessor)
            {
                if (collectionAccessor == null)
                    throw new ArgumentNullException("collectionAccessor");

                this.collectionAccessor = collectionAccessor;
            }
            #endregion

            #region Methods
            protected override void SubscribeForChanges([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                if (trackingData.Contains(dependencyObject))
                    throw new ArgumentException("Tracking changes for collection of dependencyObject already started.",
                                                "dependencyObject");

                var collection = GetCollection(dependencyObject);
                trackingData.Add(dependencyObject, collection);
                collection.CollectionChanged += OnCollectionChanged;
            }

            protected override void UnsubscribeFromChanges([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                if (!trackingData.Contains(dependencyObject))
                    throw new ArgumentException("Tracking changes for collection of dependencyObject has not been started.", "dependencyObject");

                Debug.Assert(trackingData[dependencyObject].Collection == GetCollection(dependencyObject),
                             "Collection accessor returned invalid collection",
                             "Collection accessor must return same collection beetwen SubscribeForChanges and UnsubscribeFromChanges methods call.");

                var collection = trackingData[dependencyObject].Collection;
                collection.CollectionChanged -= OnCollectionChanged;
                trackingData.Remove(dependencyObject);
            }

            protected override void NotifyChildForStartTrackingChanges([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                var data = trackingData[dependencyObject];
                Debug.Assert(!data.ContainsCollectionItems);

                foreach (var collectionElement in EnumerateCollectionOfObject(dependencyObject).Where(obj => obj != null))
                {
                    StartChildTrackingChanges(dependencyObject, collectionElement);

                    data.AddCollectionItem(collectionElement);
                }
            }

            protected override void NotifyChildForStopTrackingChanges([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                var data = trackingData[dependencyObject];

                foreach (var collectionElement in EnumerateCollectionOfObject(dependencyObject).Where(obj => obj != null))
                {
                    data.RemoveCollectionItem(collectionElement);

                    StopChildTrackingChanges(dependencyObject, collectionElement);
                }

                Debug.Assert(!data.ContainsCollectionItems);
            }

            private IEnumerable<DependencyObject> EnumerateCollectionOfObject(
                [NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                return from object obj in (IEnumerable)trackingData[dependencyObject].Collection select obj == null ? null : CastWithCheck(obj);
            }

            private INotifyCollectionChanged GetCollection([NotNull] DependencyObject dependencyObject)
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

                var collection = collectionAccessor(obj);

                if (collection == null)
                    throw new Exception("Collection accessor return null.");

                return collection;
            }

            private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs args)
            {
                Debug.Assert(sender is INotifyCollectionChanged);
                var collection = (INotifyCollectionChanged)sender;
                Debug.Assert(trackingData.Contains(collection));
                var data = trackingData[collection];
                var dependencyObject = data.DependencyObject;

                if (args.Action != NotifyCollectionChangedAction.Move && HasChild)
                    ProcessCollectionChanged(data, args);

                OnPathDataChanged(dependencyObject);
            }

            private void ProcessCollectionChanged(ObjectAndCollectionData data, NotifyCollectionChangedEventArgs args)
            {
                if (!NewAndOldItemsInfoExists(args))
                {
                    foreach (var collectionElement in data.CollectionItems.ToList())
                    {
                        data.RemoveCollectionItem(collectionElement);

                        StopChildTrackingChanges(data.DependencyObject, collectionElement);
                    }

                    NotifyChildForStartTrackingChanges(data.DependencyObject);
                    return;
                }

                if (args.OldItems != null)
                {
                    // Приведение типа безопасно, так как тип значения уже проверялся при подписке
                    foreach (var itemObject in args.OldItems.Cast<object>().Where(item => item != null).Cast<DependencyObject>())
                    {
                        data.RemoveCollectionItem(itemObject);

                        StopChildTrackingChanges(data.DependencyObject, itemObject);
                    }
                }

                if (args.NewItems != null)
                {
                    foreach (var itemObject in args.NewItems.Cast<object>().Where(item => item != null).Select(item => CastWithCheck(item)))
                    {
                        StartChildTrackingChanges(data.DependencyObject, itemObject);

                        data.AddCollectionItem(itemObject);
                    }
                }
            }
            #endregion

            #region Helpers
            private static bool NewAndOldItemsInfoExists(NotifyCollectionChangedEventArgs args)
            {
                return (args.OldItems != null && args.OldItems.Count > 0) ||
                       (args.NewItems != null && args.NewItems.Count > 0);
            }

            private static DependencyObject CastWithCheck([NotNull] object obj)
            {
                Debug.Assert(obj != null);

                DependencyObject dependencyObject;
                try
                {
                    dependencyObject = (DependencyObject)obj;
                }
                catch (InvalidCastException castException)
                {
                    throw new Exception(COLLECTION_ELEMENT_IS_NOT_DEPENDENCY_OBJECT, castException);
                }

                return dependencyObject;
            }
            #endregion
        }
    }
}