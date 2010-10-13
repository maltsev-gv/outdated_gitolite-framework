using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using JetBrains.Annotations;

namespace Resto.Framework.WpfCommon.AttachedServices
{
    public sealed partial class StaticSortings : DependencyObject
    {
        #region Fields
        private static readonly HashSet<ItemsControl> registeredItemsControls = new HashSet<ItemsControl>();
        private static readonly HashSet<SortingTracker> sortingTrackers = new HashSet<SortingTracker>();
        #endregion

        #region Dependency Properties
        public static readonly DependencyProperty ComparerProperty = RegisterAttached("Comparer", typeof(Func<object, object, int>));
        public static readonly DependencyProperty PropertyNameProperty = RegisterAttached("PropertyName", typeof(string));

        public static readonly DependencyProperty SortDirectionProperty = 
            DependencyProperty.RegisterAttached("SortDirection", typeof(ListSortDirection), typeof(StaticSortings),
                                                new PropertyMetadata(ListSortDirection.Ascending, PropertyChangedCallback));

        public static readonly DependencyProperty AssemblyNameProperty = RegisterAttached("AssemblyName", typeof(string));
        public static readonly DependencyProperty NamespacesProperty = RegisterAttached("Namespaces", typeof(string));
        public static readonly DependencyProperty SortingDataPathsProperty = RegisterAttached("SortingDataPaths", typeof(string));

        private static DependencyProperty RegisterAttached(string name, Type propType)
        {
            return DependencyProperty.RegisterAttached(name, propType, typeof(StaticSortings),
                                                       new PropertyMetadata(null, PropertyChangedCallback));
        }
        #endregion

        #region Attached Properties Getters/Setters
        public static Func<object, object, int> GetComparer([NotNull] ItemsControl itemsControl)
        {
            if (itemsControl == null)
                throw new ArgumentNullException("itemsControl");

            return (Func<object, object, int>)itemsControl.GetValue(ComparerProperty);
        }

        public static void SetComparer([NotNull] ItemsControl itemsControl, Func<object, object, int> comparer)
        {
            if (itemsControl == null)
                throw new ArgumentNullException("itemsControl");

            itemsControl.SetValue(ComparerProperty, comparer);
        }

        public static string GetPropertyName([NotNull] ItemsControl itemsControl)
        {
            if (itemsControl == null)
                throw new ArgumentNullException("itemsControl");

            return (string)itemsControl.GetValue(PropertyNameProperty);
        }

        public static void SetPropertyName([NotNull] ItemsControl itemsControl, string propertyName)
        {
            if (itemsControl == null)
                throw new ArgumentNullException("itemsControl");

            itemsControl.SetValue(PropertyNameProperty, propertyName);
        }

        public static ListSortDirection GetSortDirection([NotNull] ItemsControl itemsControl)
        {
            if (itemsControl == null)
                throw new ArgumentNullException("itemsControl");

            return (ListSortDirection)itemsControl.GetValue(SortDirectionProperty);
        }

        public static void SetSortDirection([NotNull] ItemsControl itemsControl, ListSortDirection sortDirection)
        {
            if (itemsControl == null)
                throw new ArgumentNullException("itemsControl");

            itemsControl.SetValue(SortDirectionProperty, sortDirection);
        }

        public static string GetAssemblyName([NotNull] ItemsControl itemsControl)
        {
            if (itemsControl == null)
                throw new ArgumentNullException("itemsControl");

            return (string)itemsControl.GetValue(AssemblyNameProperty);
        }

        public static void SetAssemblyName([NotNull] ItemsControl itemsControl, string assemblyName)
        {
            if (itemsControl == null)
                throw new ArgumentNullException("itemsControl");

            itemsControl.SetValue(AssemblyNameProperty, assemblyName);
        }

        public static string GetNamespaces([NotNull] ItemsControl itemsControl)
        {
            if (itemsControl == null)
                throw new ArgumentNullException("itemsControl");

            return (string)itemsControl.GetValue(NamespacesProperty);
        }

        public static void SetNamespaces([NotNull] ItemsControl itemsControl, string namespaces)
        {
            if (itemsControl == null)
                throw new ArgumentNullException("itemsControl");

            itemsControl.SetValue(NamespacesProperty, namespaces);
        }

        public static string GetSortingDataPaths([NotNull] ItemsControl itemsControl)
        {
            if (itemsControl == null)
                throw new ArgumentNullException("itemsControl");

            return (string)itemsControl.GetValue(SortingDataPathsProperty);
        }

        public static void SetSortingDataPaths([NotNull] ItemsControl itemsControl, string sortingDataPaths)
        {
            if (itemsControl == null)
                throw new ArgumentNullException("itemsControl");

            itemsControl.SetValue(SortingDataPathsProperty, sortingDataPaths);
        }
        #endregion

        #region Dependency Property Changed Handlers
        private static void PropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
        {
            var itemsControl = (ItemsControl)dependencyObject;

            lock (registeredItemsControls)
            {
                if (registeredItemsControls.Add(itemsControl))
                    sortingTrackers.Add(new SortingTracker(itemsControl));
            }
        }
        #endregion
    }
}