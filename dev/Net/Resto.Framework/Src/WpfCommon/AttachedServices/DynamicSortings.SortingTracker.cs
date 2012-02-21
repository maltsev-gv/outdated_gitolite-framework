using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls.Primitives;
using JetBrains.Annotations;
using Resto.Framework.Common;
using Resto.Framework.Common.DependencyPropertyWrappers;
using Resto.Framework.Common.ObjectPaths;

namespace Resto.Framework.WpfCommon.AttachedServices
{
    public sealed partial class DynamicSortings
    {
        private sealed class SortingTracker : SortingTrackerBase<SortingTracker>
        {
            #region Dependency Tracking
            static SortingTracker()
            {
                itemsSourcePropertyWrapper =
                    DependencyPropertyWrapper.GetWrapperFor(SourceProperty);


                var pathToButton = ObjectPath.Create<SortingTracker>(st => st.button);

                tracker.AddDependency(PathPropertyKey, st => st.GetObjectPath(),
                                      pathToButton.Combine(NamespacesProperty),
                                      pathToButton.Combine(SortingDataPathsProperty),
                                      pathToButton.Combine(AssemblyNameProperty));

                tracker.AddDependency(CustomComparerPropertyKey, st => st.GetCustomComparer(),
                                      pathToButton.Combine(ToggleButton.IsCheckedProperty),
                                      pathToButton.Combine(PropertyPathProperty),
                                      pathToButton.Combine(ComparerProperty));

                tracker.AddDependency(TrackChangesPropertyKey, st => st.button.IsVisible,
                                      pathToButton.Combine(UIElement.IsVisibleProperty));

                tracker.AddDependency(CollectionPropertyKey, st => st.GetCollection(),
                                      PathProperty.CreatePath(),
                                      TrackChangesProperty.CreatePath(),
                                      pathToButton.Combine(ToggleButton.IsCheckedProperty),
                                      pathToButton.Combine(GroupNameProperty),
                                      ViewProperty.CreatePath());
            }
            #endregion

            #region Fields
            private readonly ToggleButton button;
            #endregion

            #region Ctor
            internal SortingTracker([NotNull] ToggleButton button)
            {
                this.button = button;

                itemsSourcePropertyWrapper.AddValueChanged(button, ItemsSourcePropertyChanged);
                SetViewFromItemsSource(GetSource(button));

                tracker.Register(this);
            }
            #endregion

            #region Props
            internal ToggleButton Button
            {
                get { return button; }
            }
            #endregion

            #region Methods
            protected override string GetAssemblyName()
            {
                return DynamicSortings.GetAssemblyName(button);
            }

            protected override string GetNamespaces()
            {
                return DynamicSortings.GetNamespaces(button);
            }

            protected override string GetSortingDataPaths()
            {
                return DynamicSortings.GetSortingDataPaths(button);
            }

            private IComparer GetCustomComparer()
            {
                if (!button.IsChecked.HasValue)
                    return null;

                var sortDirection = button.IsChecked.Value ? ListSortDirection.Ascending : ListSortDirection.Descending;

                var propertyPath = GetPropertyPath(button);

                if (propertyPath != null)
                {
                    return sortDirection == ListSortDirection.Ascending
                               ? (IComparer)new AscendingPropertyComparer(propertyPath)
                               : new DescendingPropertyComparer(propertyPath);
                }

                var comparer = GetComparer(button);

                if (comparer == null)
                    return null;

                return sortDirection == ListSortDirection.Ascending
                           ? (IComparer)new AscendingComparer(comparer)
                           : new DescendingComparer(comparer);
            }

            private INotifyCollectionChanged GetCollection()
            {
                if (Path == null || !button.IsChecked.HasValue || !TrackChanges)
                    return null;

                var groupName = GetGroupName(button);
                var view = View;

                if (groupName.IsNullOrEmpty() || view == null)
                    return null;

                return view.SourceCollection as INotifyCollectionChanged;
            }
            #endregion
        }
    }
}