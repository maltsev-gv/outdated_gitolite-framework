using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using JetBrains.Annotations;

namespace Resto.Framework.WpfCommon.AttachedServices
{
    public static class GridSize
    {
        #region Attached Props
        [UsedImplicitly]
        public static readonly DependencyProperty RowsCountProperty = RegisterAttached("RowsCount", RowsCountChanged);
        [UsedImplicitly]
        public static readonly DependencyProperty ColumnsCountProperty = RegisterAttached("ColumnsCount", ColumnsCountChanged);

        private static DependencyProperty RegisterAttached(string name, PropertyChangedCallback propertyChanged)
        {
            return DependencyProperty.RegisterAttached(name, typeof(int), typeof(GridSize), new PropertyMetadata(1, propertyChanged), ValidateValueCallback);
        }

        private static bool ValidateValueCallback(object value)
        {
            return (int)value > 0;
        }

        private static void RowsCountChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
        {
            var grid = (Grid)dependencyObject;
            SetDimensionItemsCount(grid.RowDefinitions, (int)args.NewValue, heigth => new RowDefinition { Height = heigth });
        }

        private static void ColumnsCountChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
        {
            var grid = (Grid)dependencyObject;
            SetDimensionItemsCount(grid.ColumnDefinitions, (int)args.NewValue, width => new ColumnDefinition { Width = width });
        }
        #endregion

        #region AttachedProps Getters/Setters
        [UsedImplicitly]
        public static int GetRowsCount([NotNull] Grid grid)
        {
            if (grid == null)
                throw new ArgumentNullException("grid");

            return grid.RowDefinitions.Count;
        }

        [UsedImplicitly]
        public static void SetRowsCount([NotNull] Grid grid, int rowsCount)
        {
            if (grid == null)
                throw new ArgumentNullException("grid");
            Debug.Assert(rowsCount > 0);

            grid.SetValue(RowsCountProperty, rowsCount);
        }

        [UsedImplicitly]
        public static int GetColumnsCount([NotNull] Grid grid)
        {
            if (grid == null)
                throw new ArgumentNullException("grid");

            return grid.ColumnDefinitions.Count;
        }

        [UsedImplicitly]
        public static void SetColumnsCount([NotNull] Grid grid, int columnsCount)
        {
            if (grid == null)
                throw new ArgumentNullException("grid");
            Debug.Assert(columnsCount > 0);

            grid.SetValue(ColumnsCountProperty, columnsCount);
        }

        private static void SetDimensionItemsCount<T>([NotNull] IList<T> items, int count, [NotNull] Func<GridLength, T> itemsFactory)
            where T : DefinitionBase
        {
            Debug.Assert(items != null);
            Debug.Assert(count > 0);
            Debug.Assert(itemsFactory != null);

            if (items.Count == count)
                return;

            if (items.Count < count)
            {
                var itemsToAdd = count - items.Count;
                for (int i = 0; i < itemsToAdd; i++)
                    items.Add(itemsFactory(new GridLength(1, GridUnitType.Star)));
            }
            else
            {
                for (int i = items.Count - 1; i >= count; i--)
                    items.RemoveAt(i);
            }
        }
        #endregion
    }
}
