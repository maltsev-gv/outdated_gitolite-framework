using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using JetBrains.Annotations;
using Resto.Framework.Common.DependencyPropertyWrappers;
using Resto.Framework.Common.ObjectPaths;

namespace Resto.Framework.WpfCommon.AttachedServices
{
    public sealed partial class StaticSortings
    {
        private sealed class SortingTracker : SortingTrackerBase<SortingTracker>
        {
            #region Dependency Tracking
            static SortingTracker()
            {
                itemsSourcePropertyWrapper =
                    DependencyPropertyWrapper.GetWrapperFor(ItemsControl.ItemsSourceProperty);


                var pathToItemsControl = ObjectPath.Create<SortingTracker>(st => st.itemsControl);

                tracker.AddDependency(PathPropertyKey, st => st.GetObjectPath(),
                                      pathToItemsControl.Combine(AssemblyNameProperty),
                                      pathToItemsControl.Combine(NamespacesProperty),
                                      pathToItemsControl.Combine(SortingDataPathsProperty));

                tracker.AddDependency(CustomComparerPropertyKey, st => st.GetCustomComparer(),
                                      pathToItemsControl.Combine(SortDirectionProperty),
                                      pathToItemsControl.Combine(PropertyNameProperty),
                                      pathToItemsControl.Combine(ComparerProperty));

                tracker.AddDependency(TrackChangesPropertyKey, st => st.itemsControl.IsVisible,
                                      ObjectPath.Create<SortingTracker>(st => st.itemsControl).Combine(UIElement.IsVisibleProperty));

                tracker.AddDependency(CollectionPropertyKey, st => st.GetCollection(),
                                      TrackChangesProperty.CreatePath(),
                                      PathProperty.CreatePath(),
                                      ViewProperty.CreatePath());
            }
            #endregion

            #region Fields
            private readonly ItemsControl itemsControl;
            #endregion

            #region Ctor
            public SortingTracker([NotNull] ItemsControl itemsControl)
            {
                this.itemsControl = itemsControl;

                itemsSourcePropertyWrapper.AddValueChanged(itemsControl, ItemsSourcePropertyChanged);
                SetViewFromItemsSource(itemsControl.ItemsSource);

                tracker.Register(this);
            }
            #endregion

            #region Methods
            protected override string GetAssemblyName()
            {
                return StaticSortings.GetAssemblyName(itemsControl);
            }

            protected override string GetNamespaces()
            {
                return StaticSortings.GetNamespaces(itemsControl);
            }

            protected override string GetSortingDataPaths()
            {
                return StaticSortings.GetSortingDataPaths(itemsControl);
            }

            private IComparer GetCustomComparer()
            {
                var sortDirection = GetSortDirection(itemsControl);
                var propertyName = GetPropertyName(itemsControl);
                

                if (propertyName != null)
                {
                    return sortDirection == ListSortDirection.Ascending
                               ? (IComparer)new AscendingPropertyComparer(propertyName)
                               : new DescendingPropertyComparer(propertyName);
                }

                var comparer = GetComparer(itemsControl);

                if (comparer == null)
                    return null;

                return sortDirection == ListSortDirection.Ascending
                           ? (IComparer)new AscendingComparer(comparer)
                           : new DescendingComparer(comparer);
            }

            private INotifyCollectionChanged GetCollection()
            {
                if (Path == null || View == null || !TrackChanges)
                    return null;

                return (INotifyCollectionChanged)View.SourceCollection;
            }
            #endregion
        }
    }
}