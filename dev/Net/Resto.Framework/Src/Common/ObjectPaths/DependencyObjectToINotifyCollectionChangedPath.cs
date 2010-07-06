using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using JetBrains.Annotations;
using Wintellect.PowerCollections;

namespace Resto.Framework.Common.ObjectPaths
{
    public static partial class ObjectPath
    {
        private sealed class DependencyObjectToINotifyCollectionChangedPath<T> : LinkPath
        {
            #region Inner Classes
            private sealed class ObjectsAndCollectionsData
            {
                #region Fields
                private readonly CountingHashSet<DependencyObject> dependencyObjects =
                    new CountingHashSet<DependencyObject>();

                private readonly Dictionary<DependencyObject, INotifyCollectionChanged> objectToCollection =
                    new Dictionary<DependencyObject, INotifyCollectionChanged>();

                private readonly MultiDictionary<INotifyCollectionChanged, DependencyObject> collectionToObjects =
                    new MultiDictionary<INotifyCollectionChanged, DependencyObject>(false);
                #endregion

                #region Methods
                internal int GetRegistrationCountOf([NotNull] DependencyObject dependencyObject)
                {
                    Debug.Assert(dependencyObject != null);

                    return dependencyObjects.CountOf(dependencyObject);
                }

                internal bool TryIncreaseRegistrationsCountOf([NotNull] DependencyObject dependencyObject)
                {
                    Debug.Assert(dependencyObject != null);

                    if (!dependencyObjects.Contains(dependencyObject))
                        return false;

                    dependencyObjects.AddOne(dependencyObject);
                    return true;
                }

                internal bool TryDecreaseRegistrationsCountOf([NotNull] DependencyObject dependencyObject)
                {
                    Debug.Assert(dependencyObject != null);

                    if (dependencyObjects.CountOf(dependencyObject) < 2)
                        return false;

                    dependencyObjects.RemoveOne(dependencyObject);
                    return true;
                }

                internal bool Register([NotNull] DependencyObject dependencyObject, [NotNull] INotifyCollectionChanged collection)
                {
                    Debug.Assert(dependencyObject != null);
                    Debug.Assert(collection != null);
                    Debug.Assert(!dependencyObjects.Contains(dependencyObject));

                    dependencyObjects.AddOne(dependencyObject);
                    objectToCollection.Add(dependencyObject, collection);

                    var firstCollectionRegistration = !collectionToObjects.ContainsKey(collection);
                    collectionToObjects.Add(collection, dependencyObject);

                    return firstCollectionRegistration;
                }

                internal bool UnRegister([NotNull] DependencyObject dependencyObject)
                {
                    Debug.Assert(dependencyObject != null);
                    Debug.Assert(dependencyObjects.CountOf(dependencyObject) == 1);

                    dependencyObjects.RemoveOne(dependencyObject);
                    var collection = objectToCollection[dependencyObject];
                    objectToCollection.Remove(dependencyObject);
                    collectionToObjects.Remove(collection, dependencyObject);

                    return !collectionToObjects.ContainsKey(collection);
                }

                internal INotifyCollectionChanged GetCollectionFor([NotNull] DependencyObject dependencyObject)
                {
                    Debug.Assert(dependencyObject != null);
                    Debug.Assert(dependencyObjects.Contains(dependencyObject));

                    return objectToCollection[dependencyObject];
                }

                internal int GetCountOfReferencesTo([NotNull] INotifyCollectionChanged collection)
                {
                    Debug.Assert(collection != null);
                    Debug.Assert(collectionToObjects.ContainsKey(collection));

                    return collectionToObjects[collection].Count;
                }

                internal List<DependencyObject> GetObjectsReferencingTo([NotNull] INotifyCollectionChanged collection)
                {
                    Debug.Assert(collection != null);
                    Debug.Assert(collectionToObjects.ContainsKey(collection));

                    return collectionToObjects[collection].ToList();
                }
                #endregion
            }
            #endregion

            private const string COLLECTION_ELEMENT_IS_NOT_DEPENDENCY_OBJECT =
                "Value of collection element is not dependency object. Path too long. Some of 'Combine()' method call was invalid.";

            #region Fields
            private readonly Func<T, INotifyCollectionChanged> collectionAccessor;

            private readonly ObjectsAndCollectionsData trackingData = new ObjectsAndCollectionsData();

            private readonly Dictionary<INotifyCollectionChanged, Bag<DependencyObject>> collectionToCollectionItems =
                    new Dictionary<INotifyCollectionChanged, Bag<DependencyObject>>();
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

                if (trackingData.TryIncreaseRegistrationsCountOf(dependencyObject))
                    return;

                var collection = GetCollection(dependencyObject);
                if (trackingData.Register(dependencyObject, collection))
                    collection.CollectionChanged += OnCollectionChanged;
            }

            protected override void UnsubscribeFromChanges([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                if (trackingData.GetRegistrationCountOf(dependencyObject) == 0)
                    throw new ArgumentException("Tracking changes for collection of dependencyObject has not been started.", "dependencyObject");

                Debug.Assert(ReferenceEquals(trackingData.GetCollectionFor(dependencyObject), GetCollection(dependencyObject)),
                             "Collection accessor returned invalid collection",
                             "Collection accessor must return same collection beetwen SubscribeForChanges and UnsubscribeFromChanges methods call.");

                if (trackingData.TryDecreaseRegistrationsCountOf(dependencyObject))
                    return;

                var collection = trackingData.GetCollectionFor(dependencyObject);
                if (trackingData.UnRegister(dependencyObject))
                    collection.CollectionChanged -= OnCollectionChanged;
            }

            protected override void NotifyChildrenForStartTrackingChanges([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                if (trackingData.GetRegistrationCountOf(dependencyObject) > 1)
                    return;

                var collection = trackingData.GetCollectionFor(dependencyObject);

                Bag<DependencyObject> collectionItems;
                if (!collectionToCollectionItems.TryGetValue(collection, out collectionItems))
                {
                    collectionItems = new Bag<DependencyObject>(EnumerateCollection(collection));
                    collectionToCollectionItems.Add(collection, collectionItems);
                }

                foreach (var item in collectionItems)
                {
                    StartChildTrackingChanges(dependencyObject, item, 1);
                }
            }

            protected override void NotifyChildrenForStopTrackingChanges([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                if (trackingData.GetRegistrationCountOf(dependencyObject) > 1)
                    return;

                var collection = trackingData.GetCollectionFor(dependencyObject);
                var collectionItems = collectionToCollectionItems[collection];

                foreach (var item in collectionItems)
                {
                    StopChildTrackingChanges(dependencyObject, item, false);
                }

                if (trackingData.GetCountOfReferencesTo(collection) == 1)
                    collectionToCollectionItems.Remove(collection);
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
                var collection = (INotifyCollectionChanged)sender;
                var referencingObjects = trackingData.GetObjectsReferencingTo(collection);

                Debug.Assert(referencingObjects.Count > 0);

                if (args.Action != NotifyCollectionChangedAction.Move && HasChildren)
                    ProcessCollectionChanged(collection, referencingObjects, args);

                foreach (var dependencyObject in referencingObjects)
                {
                    OnPathDataChanged(dependencyObject);
                }
            }

            private void ProcessCollectionChanged([NotNull] INotifyCollectionChanged collection,
                [NotNull] IEnumerable<DependencyObject> referencingObjects, NotifyCollectionChangedEventArgs args)
            {
                var collectionItems = collectionToCollectionItems[collection];

                if (!NewAndOldItemsInfoExists(args))
                {
                    foreach (var collectionItem in collectionItems)
                    {
                        foreach (var dependencyObject in referencingObjects)
                        {
                            StopChildTrackingChanges(dependencyObject, collectionItem, false);
                        }
                    }

                    collectionItems.Clear();

                    foreach (var collectionItem in EnumerateCollection(collection))
                    {
                        collectionItems.Add(collectionItem);
                        foreach (var dependencyObject in referencingObjects)
                        {
                            StartChildTrackingChanges(dependencyObject, collectionItem, 1);
                        }
                    }

                    return;
                }

                if (args.OldItems != null)
                {
                    // Приведение типа безопасно, так как тип значения уже проверялся при подписке
                    foreach (var itemObject in args.OldItems.Cast<DependencyObject>().Where(item => item != null))
                    {
                        collectionItems.Remove(itemObject);
                        foreach (var dependencyObject in referencingObjects)
                        {
                            StopChildTrackingChanges(dependencyObject, itemObject, false);
                        }
                    }
                }

                if (args.NewItems != null)
                {
                    foreach (var itemObject in args.NewItems.Cast<object>().Where(item => item != null).Select(item => CastWithCheck(item)))
                    {
                        collectionItems.Add(itemObject);
                        foreach (var dependencyObject in referencingObjects)
                        {
                            StartChildTrackingChanges(dependencyObject, itemObject, 1);
                        }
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

            private static IEnumerable<DependencyObject> EnumerateCollection([NotNull] INotifyCollectionChanged collection)
            {
                Debug.Assert(collection != null);

                return from object obj in (IEnumerable)collection
                       where obj != null
                       select CastWithCheck(obj);
            }

            private static DependencyObject CastWithCheck([NotNull] object obj)
            {
                Debug.Assert(obj != null);

                try
                {
                    return (DependencyObject)obj;
                }
                catch (InvalidCastException castException)
                {
                    throw new Exception(COLLECTION_ELEMENT_IS_NOT_DEPENDENCY_OBJECT, castException);
                }
            }
            #endregion
        }
    }
}