using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Data;
using JetBrains.Annotations;
using Resto.Framework.Common;
using Resto.Framework.Common.DependencyPropertyWrappers;
using Resto.Framework.Common.DependencyTracking;
using Resto.Framework.Common.ObjectPaths;
using Expression = System.Linq.Expressions.Expression;

namespace Resto.Framework.WpfCommon.AttachedServices
{
    #region Comparers
    internal abstract class PropertyComparer
    {
        private readonly string propertyPath;
        private Func<object, IComparable> getter;

        protected PropertyComparer(string propertyPath)
        {
            this.propertyPath = propertyPath;
        }

        protected IComparable GetPropertyValue(object obj)
        {
            EnsureGetterCreated(obj);
            return getter(obj);
        }

        private void EnsureGetterCreated(object obj)
        {
            if (getter != null)
                return;

            Debug.Print("Sortings: property path - {0}, object type - {1}", propertyPath, obj.GetType());

            var parameterExpression = Expression.Parameter(typeof(object), "obj");

            var splittedProperties = propertyPath.Split('.');
            var memberExpression = Expression.Property(Expression.Convert(parameterExpression, obj.GetType()), splittedProperties[0]);

            for (var i = 1; i < splittedProperties.Length; i++)
                memberExpression = Expression.Property(memberExpression, GetPropertyInfo(memberExpression.Type, splittedProperties[i]));

            var lambdaExpression = Expression.Lambda(Expression.Convert(memberExpression, typeof(IComparable)), parameterExpression);
            getter = (Func<object, IComparable>)lambdaExpression.Compile();
        }

        /// <summary>
        /// Выполняет поиск свойства по указанному типу.
        /// Для интерфейсов невозможно напрямую получить свойство базового интерфейса,
        /// поэтому необходимо получать его через базовый тип.
        /// </summary>
        [NotNull]
        private static PropertyInfo GetPropertyInfo(Type type, string propertyName)
        {
            return type.GetProperty(propertyName)
                ?? type.GetInterfaces()
                       .Select(baseType => baseType.GetProperty(propertyName))
                       .First(propertyInfo => propertyInfo != null);
        }
    }

    internal sealed class AscendingPropertyComparer : PropertyComparer, IComparer
    {
        public AscendingPropertyComparer(string propertyName)
            : base(propertyName)
        { }

        public int Compare(object x, object y)
        {
            var valueX = GetPropertyValue(x);
            var valueY = GetPropertyValue(y);

            if (Equals(valueX, valueY))
                return 0;
            if (!(valueY is ValueType) && valueY == null)
                return 1;
            if (!(valueX is ValueType) && valueX == null)
                return -1;

            return valueX.CompareTo(valueY);
        }
    }

    internal sealed class DescendingPropertyComparer : PropertyComparer, IComparer
    {
        private readonly AscendingPropertyComparer ascendingPropertyComparer;

        public DescendingPropertyComparer(string propertyName)
            : base(propertyName)
        {
            ascendingPropertyComparer = new AscendingPropertyComparer(propertyName);
        }

        public int Compare(object x, object y)
        {
            return -Math.Sign(ascendingPropertyComparer.Compare(x, y));
        }
    }

    internal sealed class AscendingComparer : IComparer
    {
        private readonly Func<object, object, int> comparer;

        public AscendingComparer(Func<object, object, int> comparer)
        {
            this.comparer = comparer;
        }

        public int Compare(object x, object y)
        {
            return comparer(x, y);
        }
    }

    internal sealed class DescendingComparer : IComparer
    {
        private readonly Func<object, object, int> comparer;

        public DescendingComparer(Func<object, object, int> comparer)
        {
            this.comparer = comparer;
        }

        public int Compare(object x, object y)
        {
            return -Math.Sign(comparer(x, y));
        }
    }
    #endregion

    #region Sorting Trackers
    internal abstract class SortingTrackerBase<T> : DependencyObject where T : SortingTrackerBase<T>
    {
        #region Dependency Properties
        protected static readonly DependencyPropertyKey PathPropertyKey =
            DependencyPropertyHelper<T>.RegisterReadOnly(st => st.Path, null, PathPropertyChanged);
        protected static readonly DependencyProperty PathProperty = PathPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey ViewPropertyKey =
            DependencyPropertyHelper<T>.RegisterReadOnly(st => st.View, null, ViewPropertyChanged);
        protected static readonly DependencyProperty ViewProperty = ViewPropertyKey.DependencyProperty;

        protected static readonly DependencyPropertyKey CollectionPropertyKey =
            DependencyPropertyHelper<T>.RegisterReadOnly(st => st.Collection, null, CollectionPropertyChanged);
        protected static readonly DependencyProperty CollectionProperty = CollectionPropertyKey.DependencyProperty;

        protected static readonly DependencyPropertyKey CustomComparerPropertyKey =
            DependencyPropertyHelper<T>.RegisterReadOnly(st => st.CustomComparer, null, CustomComparerOrTrackChangesPropertyChanged);
        protected static readonly DependencyProperty CustomComparerProperty = CustomComparerPropertyKey.DependencyProperty;

        protected static readonly DependencyPropertyKey TrackChangesPropertyKey =
            DependencyPropertyHelper<T>.RegisterReadOnly(st => st.TrackChanges, false, CustomComparerOrTrackChangesPropertyChanged);
        protected static readonly DependencyProperty TrackChangesProperty = TrackChangesPropertyKey.DependencyProperty;
        #endregion

        #region Dependency Tracking

        #region Fields
        protected static readonly DependenciesTracker<T> tracker;

        protected static IDependencyPropertyWrapper itemsSourcePropertyWrapper;
        private static readonly IDependencyPropertyWrapper collectionViewSourceViewPropertyWrapper;
        #endregion

        static SortingTrackerBase()
        {
            collectionViewSourceViewPropertyWrapper = DependencyPropertyWrapper.GetWrapperFor(CollectionViewSource.ViewProperty);

            tracker = new DependenciesTracker<T>();
        }

        #region Methods
        protected void ItemsSourcePropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
        {
            var oldValue = args.OldValue;
            if (oldValue != null && oldValue is CollectionViewSource)
                collectionViewSourceViewPropertyWrapper.RemoveValueChanged((DependencyObject)oldValue, CollectionViewSourceViewPropertyChanged);

            SetViewFromItemsSource(args.NewValue);
        }

        protected void SetViewFromItemsSource(object itemsSource)
        {
            if (itemsSource is ListCollectionView)
            {
                View = (ListCollectionView)itemsSource;
            }
            else if (itemsSource is CollectionViewSource)
            {
                collectionViewSourceViewPropertyWrapper.AddValueChanged((DependencyObject)itemsSource, CollectionViewSourceViewPropertyChanged);
                SetViewFromCollectionViewSource((CollectionViewSource)itemsSource);
            }
            else
            {
                View = (ListCollectionView)CollectionViewSource.GetDefaultView(itemsSource);
            }
        }

        private void CollectionViewSourceViewPropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
        {
            SetViewFromCollectionViewSource((CollectionViewSource)dependencyObject);
        }

        private void SetViewFromCollectionViewSource(CollectionViewSource collectionViewSource)
        {
            if (collectionViewSource.View == null)
                View = null;
            else
                View = (ListCollectionView)collectionViewSource.View;
        }
        #endregion

        #endregion

        #region Fields
        private INotifyCollectionChanged trackingCollection;
        #endregion

        #region Props
        protected ObjectPath.Path Path
        {
            get { return (ObjectPath.Path)GetValue(PathProperty); }
        }

        protected ListCollectionView View
        {
            get { return (ListCollectionView)GetValue(ViewProperty); }
            private set { SetValue(ViewPropertyKey, value); }
        }

        private INotifyCollectionChanged Collection
        {
            get { return (INotifyCollectionChanged)GetValue(CollectionProperty); }
        }

        private IComparer CustomComparer
        {
            get { return (IComparer)GetValue(CustomComparerProperty); }
        }

        protected bool TrackChanges
        {
            get { return (bool)GetValue(TrackChangesProperty); }
        }
        #endregion

        #region Methods
        protected abstract string GetAssemblyName();
        protected abstract string GetNamespaces();
        protected abstract string GetSortingDataPaths();

        protected ObjectPath.Path GetObjectPath()
        {
            return GetObjectPath(GetAssemblyName(), GetNamespaces(), GetSortingDataPaths());
        }
        #endregion

        #region Property Changed Handlers
        private static void CustomComparerOrTrackChangesPropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
        {
            var sortingTracker = (T)dependencyObject;

            if (sortingTracker.View == null)
                return;

            if (sortingTracker.CustomComparer != null)
                sortingTracker.View.CustomSort = sortingTracker.TrackChanges ? sortingTracker.CustomComparer : null;
        }

        private static void ViewPropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
        {
            var sortingTracker = (T)dependencyObject;

            if (args.OldValue != null)
                ((ListCollectionView)args.NewValue).CustomSort = null;

            if (args.NewValue != null && sortingTracker.CustomComparer != null)
                ((ListCollectionView)args.NewValue).CustomSort = sortingTracker.CustomComparer;
        }

        private static void PathPropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
        {
            var sortingTracker = (T)dependencyObject;
            var oldValue = (ObjectPath.Path)args.OldValue;
            var newValue = (ObjectPath.Path)args.NewValue;

            if (oldValue != null)
            {
                if (sortingTracker.trackingCollection != null)
                    oldValue.StopTrackingChanges(sortingTracker);

                oldValue.PathDataChanged -= PathDataChanged;
            }

            if (newValue != null)
            {
                newValue.PathDataChanged += PathDataChanged;

                if (sortingTracker.trackingCollection != null)
                    newValue.StartTrackingChanges(sortingTracker);
            }
        }

        private static void CollectionPropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
        {
            var sortingTracker = (T)dependencyObject;
            var oldValue = (INotifyCollectionChanged)args.OldValue;
            var newValue = (INotifyCollectionChanged)args.NewValue;

            if (oldValue != null)
                sortingTracker.Path.StopTrackingChanges(sortingTracker);

            sortingTracker.trackingCollection = newValue;

            if (newValue != null)
                sortingTracker.Path.StartTrackingChanges(sortingTracker);
        }

        private static void PathDataChanged(ObjectPath.Path path, DependencyObject dependencyObject)
        {
            var view = ((T)dependencyObject).View;

            var customSort = view.CustomSort;
            view.CustomSort = null;
            view.CustomSort = customSort;
        }
        #endregion

        #region Static Members

        #region Fields
        private static readonly Func<string, Type> GetTypeByName = CacheExtensions.Memoize<string, Type>(Type.GetType, true);

        private static readonly Regex RegexMatch = new Regex(@"\([^.\)]+\.[^.\)]+\)(\.\([^.\)]+\.[^.\)]+\))*", RegexOptions.Compiled);
        private static readonly Regex RegexParse = new Regex(@"\(([^.\)]+\.[^.\)]+)\)", RegexOptions.Compiled);
        #endregion

        #region Methods
        private static ObjectPath.Path GetObjectPath(string assemblyNameString, string namespacesString, string sortingDataPathsString)
        {
            if (assemblyNameString.IsNullOrEmptyOrWhiteSpace() || namespacesString.IsNullOrEmptyOrWhiteSpace() || sortingDataPathsString.IsNullOrEmptyOrWhiteSpace())
                return null;

            assemblyNameString = assemblyNameString.Trim();

            var namespaces = GetNamespacesList(namespacesString).ToList();
            if (namespaces.Count == 0)
                throw new Exception(string.Format("Invalid namespaces value: '{0}'", namespacesString));

            var pathToCollection = ObjectPath.Create<T>(cd => cd.trackingCollection);
            var chainObjectPaths = new List<ObjectPath.Path>();

            foreach (var chainPath in GetChainPaths(sortingDataPathsString))
            {
                var chainObjectPath = pathToCollection;

                foreach (var pathChunk in GetPathDependencyProperties(chainPath))
                {
                    var typeAndDPNames = GetTypeAndDependencyPropertyNames(pathChunk);
                    var type = GetType(typeAndDPNames.First, assemblyNameString, namespaces);
                    var dp = GetDependencyProperty(typeAndDPNames.Second, type);

                    chainObjectPath = chainObjectPath.Combine(dp);
                }

                chainObjectPaths.Add(chainObjectPath);
            }

            return chainObjectPaths.Count == 1 ? chainObjectPaths[0] : chainObjectPaths.Merge();
        }

        private static Type GetType(string typeName, string assemblyName, IEnumerable<string> possibleNamespaces)
        {
            var type = possibleNamespaces
                .Select(ns => GetTypeByName(ns + "." + typeName + ", " + assemblyName))
                .FirstOrDefault(t => t != null);

            if (type == null)
                throw new Exception(string.Format("Type '{0}' in namespaces {1} not exists", typeName,
                    possibleNamespaces.Select(n => string.Format("'{0}'", n)).Join(", ")));

            return type;
        }

        private static DependencyProperty GetDependencyProperty(string dependencyPropertyName, Type ownerType)
        {
            var dp = DependencyPropertyDescriptor.FromName(dependencyPropertyName, ownerType, ownerType);

            if (dp == null)
                throw new Exception(string.Format("DependencyProperty '{0}' for type '{1}' not exists", dependencyPropertyName, ownerType));

            return dp.DependencyProperty;
        }

        // Input string syntax: "Resto.Front.Model;Resto.Front.Model.Reserves"
        // Returns: ["Resto.Front.Model", "Resto.Front.Model.Reserves"]
        private static IEnumerable<string> GetNamespacesList(string namespaces)
        {
            return namespaces.Split(';').Where(s => !s.IsNullOrEmptyOrWhiteSpace()).Select(s => s.Trim());
        }

        // Input string syntax: "(Type1.DP1).(Type2.DP2);(Type3.DP3).(Type4.DP4)"
        // Returns: ["(Type1.DP1).(Type2.DP2)", "(Type3.DP3).(Type4.DP4)"]
        private static IEnumerable<string> GetChainPaths(string paths)
        {
            return paths.Split(';').Where(s => !s.IsNullOrEmptyOrWhiteSpace()).Select(s => s.Trim());
        }

        // Input string syntax: "(Type1.DP1).(Type2.DP2)"
        // Returns: ["Type1.DP1", "Type2.DP2"]
        private static IEnumerable<string> GetPathDependencyProperties(string chainPath)
        {
            if (!chainPath.Match(RegexMatch))
                throw new Exception(string.Format("Invalid syntax in SortingDataPathsProperty value: '{0}'", chainPath));

            return RegexParse.Matches(chainPath).Cast<Match>().Select(m => m.Groups[1].Value);
        }

        // Input string syntax: "Type1.DP1"
        // Returns: Pair("Type1", "DP1")
        private static Pair<string, string> GetTypeAndDependencyPropertyNames(string pathChunk)
        {
            var splitted = pathChunk
                .Split('.')
                .Select(s => s.Trim())
                .ToList();

            if (splitted.Count != 2 || splitted.Any(s => s.Length == 0))
                throw new Exception(string.Format("Invalid syntax in SortingDataPathsProperty value: '{0}'", pathChunk));

            return new Pair<string, string>(splitted[0], splitted[1]);
        }
        #endregion

        #endregion
    }
    #endregion
}