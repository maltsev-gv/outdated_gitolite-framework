using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls.Primitives;
using Resto.Framework.Common;

namespace Resto.Framework.WpfCommon.AttachedServices
{
    public sealed partial class DynamicSortings : DependencyObject
    {
        #region Fields
        private static readonly HashSetMultiDictionary<string, ToggleButton> groupNameToElements =
            new HashSetMultiDictionary<string, ToggleButton>();
        private static readonly HashSet<SortingTracker> columns = new HashSet<SortingTracker>();
        #endregion

        #region Dependency Properties
        public static readonly DependencyProperty GroupNameProperty =
            DependencyProperty.RegisterAttached("GroupName", typeof(string), typeof(DynamicSortings),
                                                new PropertyMetadata(null, OnGroupNameChanged));

        public static readonly DependencyProperty ComparerProperty =
            DependencyProperty.RegisterAttached("Comparer", typeof(Func<object, object, int>), typeof(DynamicSortings));

        public static readonly DependencyProperty PropertyPathProperty =
            DependencyProperty.RegisterAttached("PropertyPath", typeof(string), typeof(DynamicSortings));

        public static readonly DependencyProperty SourceProperty =
            DependencyProperty.RegisterAttached("Source", typeof(object), typeof(DynamicSortings));

        public static readonly DependencyProperty AssemblyNameProperty =
            DependencyProperty.RegisterAttached("AssemblyName", typeof(string), typeof(DynamicSortings));

        public static readonly DependencyProperty NamespacesProperty =
            DependencyProperty.RegisterAttached("Namespaces", typeof(string), typeof(DynamicSortings));

        public static readonly DependencyProperty SortingDataPathsProperty =
            DependencyProperty.RegisterAttached("SortingDataPaths", typeof(string), typeof(DynamicSortings));
        #endregion

        #region Methods

        #region Attached Properties Getters/Setters
        public static string GetGroupName(ToggleButton element)
        {
            if (element == null)
                throw new ArgumentNullException("element");

            return (string)element.GetValue(GroupNameProperty);
        }

        public static void SetGroupName(ToggleButton element, string value)
        {
            if (element == null)
                throw new ArgumentNullException("element");

            element.SetValue(GroupNameProperty, value);
        }

        public static Func<object, object, int> GetComparer(ToggleButton element)
        {
            if (element == null)
                throw new ArgumentNullException("element");

            return (Func<object, object, int>)element.GetValue(ComparerProperty);
        }

        public static void SetComparer(ToggleButton element, Func<object, object, int> value)
        {
            if (element == null)
                throw new ArgumentNullException("element");

            element.SetValue(ComparerProperty, value);
        }

        public static string GetPropertyPath(ToggleButton element)
        {
            if (element == null)
                throw new ArgumentNullException("element");

            return (string)element.GetValue(PropertyPathProperty);
        }

        public static void SetPropertyPath(ToggleButton element, string value)
        {
            if (element == null)
                throw new ArgumentNullException("element");

            element.SetValue(PropertyPathProperty, value);
        }

        public static object GetSource(ToggleButton element)
        {
            if (element == null)
                throw new ArgumentNullException("element");

            return element.GetValue(SourceProperty);
        }

        public static void SetSource(ToggleButton element, object value)
        {
            if (element == null)
                throw new ArgumentNullException("element");

            element.SetValue(SourceProperty, value);
        }

        public static string GetAssemblyName(ToggleButton element)
        {
            if (element == null)
                throw new ArgumentNullException("element");

            return (string)element.GetValue(AssemblyNameProperty);
        }

        public static void SetAssemblyName(ToggleButton element, string value)
        {
            if (element == null)
                throw new ArgumentNullException("element");

            element.SetValue(AssemblyNameProperty, value);
        }

        public static string GetNamespaces(ToggleButton element)
        {
            if (element == null)
                throw new ArgumentNullException("element");

            return (string)element.GetValue(NamespacesProperty);
        }

        public static void SetNamespaces(ToggleButton element, string value)
        {
            if (element == null)
                throw new ArgumentNullException("element");

            element.SetValue(NamespacesProperty, value);
        }

        public static string GetSortingDataPaths(ToggleButton element)
        {
            if (element == null)
                throw new ArgumentNullException("element");

            return (string)element.GetValue(SortingDataPathsProperty);
        }

        public static void SetSortingDataPaths(ToggleButton element, string value)
        {
            if (element == null)
                throw new ArgumentNullException("element");

            element.SetValue(SortingDataPathsProperty, value);
        }
        #endregion

        #region Dependency Property Changed Handlers
        private static void OnGroupNameChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var element = (ToggleButton)d;
            var newValue = e.NewValue as string;
            var oldValue = e.OldValue as string;

            if (newValue == oldValue)
                return;

            if (oldValue.IsNullOrEmpty())
            {
                if (!newValue.IsNullOrEmpty())
                {
                    RegisterButtonInGroup(newValue, element);

                    lock (columns)
                    {
                        columns.Add(new SortingTracker(element));
                    }
                }
            }
            else
            {
                UnregisterButtonFromGroup(oldValue, element);

                if (newValue.IsNullOrEmpty())
                {
                    lock (columns)
                    {
                        columns.RemoveWhere(cd => cd.Button == element);
                    }
                }
                else
                {
                    RegisterButtonInGroup(newValue, element);
                }
            }
        }
        #endregion

        private static void RegisterButtonInGroup(string groupName, ToggleButton element)
        {
            lock (groupNameToElements)
            {
                groupNameToElements[groupName].Add(element);
            }
            element.Checked += ToggleButtonChecked;
            element.Unchecked += ToggleButtonUnchecked;
        }

        private static void UnregisterButtonFromGroup(string groupName, ToggleButton element)
        {
            lock (groupNameToElements)
            {
                groupNameToElements[groupName].Remove(element);
            }
            element.Checked -= ToggleButtonChecked;
            element.Unchecked -= ToggleButtonUnchecked;
        }

        private static void ToggleButtonChecked(object sender, RoutedEventArgs e)
        {
            var button = (ToggleButton)sender;
            UpdateIsCheckedForButtonsInGroup(button);
        }

        private static void ToggleButtonUnchecked(object sender, RoutedEventArgs e)
        {
            var button = (ToggleButton)sender;
            UpdateIsCheckedForButtonsInGroup(button);
        }

        private static void UpdateIsCheckedForButtonsInGroup(ToggleButton currentSortingButton)
        {
            var elements = groupNameToElements[GetGroupName(currentSortingButton)];

            foreach (var btn in elements.Where(btn => btn != currentSortingButton))
            {
                btn.IsChecked = null;
            }
        }
        #endregion
    }
}