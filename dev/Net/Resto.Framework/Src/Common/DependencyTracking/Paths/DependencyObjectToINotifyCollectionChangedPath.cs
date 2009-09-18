using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using JetBrains.Annotations;

namespace Resto.Framework.Common.DependencyTracking.Paths
{
    public static partial class Path
    {
        private sealed class DependencyObjectToINotifyCollectionChangedPath<T> : BasePath
        {
            private const string COLLECTION_ELEMENT_IS_NOT_DEPENDENCY_OBJECT =
                "Value of collection element is not dependency object. Path too long. Some of 'Combine()' method call was invalid.";

            #region Fields
            private readonly Func<T, INotifyCollectionChanged> collectionAccessor;

            private readonly Dictionary<DependencyObject, INotifyCollectionChanged> objectToCollection =
                new Dictionary<DependencyObject, INotifyCollectionChanged>();

            private readonly Dictionary<INotifyCollectionChanged, DependencyObject> collectionToObject =
                new Dictionary<INotifyCollectionChanged, DependencyObject>();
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

                if (objectToCollection.ContainsKey(dependencyObject))
                    throw new ArgumentException("Tracking changes for collection of dependencyObject already started.",
                                                "dependencyObject");

                var collection = GetCollection(dependencyObject);
                objectToCollection.Add(dependencyObject, collection);
                collectionToObject.Add(collection, dependencyObject);
                collection.CollectionChanged += OnCollectionChanged;
            }

            protected override void UnsubscribeFromChanges([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                if (!objectToCollection.ContainsKey(dependencyObject))
                    throw new ArgumentException(
                        "Tracking changes for collection of dependencyObject has not been started.", "dependencyObject");

                Debug.Assert(objectToCollection[dependencyObject] == GetCollection(dependencyObject),
                    "Collection accessor returned invalid collection",
                    "Collection accessor must return same collection beetwen SubscribeForChanges and UnsubscribeFromChanges methods call.");

                var collection = objectToCollection[dependencyObject];
                collection.CollectionChanged -= OnCollectionChanged;
                objectToCollection.Remove(dependencyObject);
                collectionToObject.Remove(collection);
            }

            protected override void NotifyChildForStartTrackingChanges([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                foreach (
                    var collectionElement in EnumerateCollectionOfObject(dependencyObject).Where(obj => obj != null))
                {
                    StartChildTrackingChanges(dependencyObject, collectionElement);
                }
            }

            protected override void NotifyChildForStopTrackingtChanges([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                foreach (
                    var collectionElement in EnumerateCollectionOfObject(dependencyObject).Where(obj => obj != null))
                {
                    StopChildTrackingChanges(dependencyObject, collectionElement);
                }
            }

            private IEnumerable<DependencyObject> EnumerateCollectionOfObject(
                [NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);
                Debug.Assert(objectToCollection.ContainsKey(dependencyObject));

                foreach (var obj in (IEnumerable)objectToCollection[dependencyObject])
                {
                    if (obj == null)
                        yield return null;

                    DependencyObject currentObject;
                    try
                    {
                        currentObject = (DependencyObject)obj;
                    }
                    catch (InvalidCastException castException)
                    {
                        throw new Exception(COLLECTION_ELEMENT_IS_NOT_DEPENDENCY_OBJECT, castException);
                    }

                    yield return currentObject;
                }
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
                Debug.Assert(collectionToObject.ContainsKey(collection));
                var dependencyObject = collectionToObject[collection];

                if (HasChild)
                {
                    if (args.OldItems != null)
                    {
                        foreach (var item in args.OldItems)
                        {
                            if (item == null)
                                continue;

                            StopChildTrackingChanges(dependencyObject, (DependencyObject)item);
                                // Приведение типа безопасно, так как тип значения уже проверялся при подписке
                        }
                    }

                    if (args.NewItems != null)
                    {
                        foreach (var item in args.NewItems)
                        {
                            if (item == null)
                                continue;

                            try
                            {
                                StartChildTrackingChanges(dependencyObject, (DependencyObject)item);
                            }
                            catch (InvalidCastException castException)
                            {
                                throw new Exception(COLLECTION_ELEMENT_IS_NOT_DEPENDENCY_OBJECT, castException);
                            }
                        }
                    }
                }

                OnPathDataChanged(dependencyObject);
            }
            #endregion
        }
    }
}