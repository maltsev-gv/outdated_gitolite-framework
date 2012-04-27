using System;
using System.Linq;
using DevExpress.Data;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using DevExpress.XtraGrid;
namespace Resto.Framework.UI.Common
{
    public static class RestoGridExtentions
    {
        public static int GetGroupRowsCount(this GridView gridView)
        {
            if(gridView == null)
            {
                return 0;
            }
            int ind = -1;
            int count = 0;
            while(gridView.IsValidRowHandle(ind))
            {
                ind--;
                count++;
            }
            return count;
        }

        public static void SelectRowsWithExpand(this GridView gridView, List<int> rowsToSelect)
        {
            foreach (int ind in rowsToSelect)
            {
                int parentHandle = gridView.GetParentRowHandle(ind);
                if (gridView.IsValidRowHandle(parentHandle) && gridView.IsGroupRow(parentHandle))
                {
                    gridView.ExpandGroupRowFromDownToUp(parentHandle);
                }
                gridView.SelectRow(ind);
            }
        }

        public static void ExpandGroupRowFromDownToUp(this GridView gridView, int groupRowHandle)
        {
            if (gridView == null)
            {
                return;
            }
            if (!gridView.IsValidRowHandle(groupRowHandle) || !gridView.IsGroupRow(groupRowHandle))
            {
                return;
            }
            int parentRowHandle = gridView.GetParentRowHandle(groupRowHandle);
            gridView.ExpandGroupRow(groupRowHandle);
            if (gridView.IsValidRowHandle(parentRowHandle) && gridView.IsGroupRow(parentRowHandle))
            {
                gridView.ExpandGroupRowFromDownToUp(parentRowHandle);
            }
        }

        /// <summary>
        /// Метод возвращает старшего предка заданной строки
        /// </summary>
        public static int GetHighParentRowHandle(this GridView gridView, int rowHandle)
        {
            Contract.Requires(gridView != null);
            Contract.Requires(rowHandle != GridControl.InvalidRowHandle);

            int parent = rowHandle;
            while (gridView.GetParentRowHandle(parent) != GridControl.InvalidRowHandle)
            {
                parent = gridView.GetParentRowHandle(parent);
            }
            return parent;
        }

        /// <summary>
        /// Метод возвращает все записи, которые находятся в заданной группе
        /// </summary>
        /// <param name="gridView"></param>
        /// <param name="groupRowHandle">хэндл строки-группы</param>
        public static IEnumerable<T> GetChildRowsInGroup<T>(this GridView gridView, int groupRowHandle) where T : class
        {
            Contract.Requires(gridView != null);
            Contract.Requires(gridView.IsGroupRow(groupRowHandle));

            return gridView.GetChildHandlesInGroup(groupRowHandle).Select(h => gridView.GetRow<T>(h));
        }

        private static IEnumerable<int> GetChildHandlesInGroup(this GridView gridView, int groupRowHandle)
        {
            int childCount = gridView.GetChildRowCount(groupRowHandle);
            for (int i = 0; i < childCount; i++)
            {
                int childHandle = gridView.GetChildRowHandle(groupRowHandle, i);
                if (!gridView.IsGroupRow(childHandle))
                {
                    yield return childHandle;
                }
                else
                {
                    foreach (int handle in gridView.GetChildHandlesInGroup(childHandle))
                    {
                        yield return handle;
                    }
                }
            }            
        }

        /// <summary>
        /// Метод возвращает запись, которая соответствует данному хэндлу строки грида.
        /// </summary>
        /// <typeparam name="T">Тип элемента записи грида.</typeparam>
        /// <param name="gridView"></param>
        /// <param name="rowHandle">Хэндл строки грида для получения по нему записи.</param>
        /// <returns>Запись коллекции, которая соответствует данному хэндлу строки грида.</returns>
        public static T GetRow<T>(this GridView gridView, int rowHandle) where T : class
        {
            Contract.Requires(gridView != null);

            if (gridView.IsDataRow(rowHandle) || gridView.IsNewItemRow(rowHandle))
            {
                return (T)gridView.GetRow(rowHandle);
            }
            else
            {
                return null;
            }
        }


        /// <summary>
        /// Метод возвращает запись, которая соответствует сфокусированной строке грида.
        /// </summary>
        /// <typeparam name="T">Тип элемента записи грида.</typeparam>
        public static T GetFocusedRow<T>(this GridView gridView) where T : class
        {
            Contract.Requires(gridView != null);

            return (T)gridView.GetFocusedRow();
        }

        /// <summary>
        /// Возвращает список записей выделенных строк.
        /// Если выделена группа, возвращаются все её дочерние записи.
        /// </summary>
        /// <typeparam name="T">Тип данных, возвращаемых записей.</typeparam>
        public static IEnumerable<T> GetSelectedRecordsHierarchy<T>(this GridView gridView) where T : class
        {
            IEnumerable<int> handles = gridView.GetSelectedRowHandles(true);

            foreach (var rowHandle in handles)
            {
                yield return gridView.GetRow<T>(rowHandle);
            }            
        }

        /// <summary>
        /// Возвращает список записей, выделенных строк.
        /// </summary>
        /// <typeparam name="T">Тип данных, возвращаемых записей.</typeparam>
        public static IEnumerable<T> GetSelectedRecords<T>(this GridView gridView) where T : class
        {
            IEnumerable<int> handles = gridView.GetSelectedRowHandles(false);

            foreach (var rowHandle in handles)
            {
                yield return gridView.GetRow<T>(rowHandle);
            }            
        }

        private static IEnumerable<int> GetSelectedRowHandles(this GridView gridView, bool useRecordsFromSelectedGroups)
        {
            var handlesSet = new HashSet<int>();

            foreach (var rowHandle in gridView.GetSelectedRows().Where(gridView.IsValidRowHandle))
            {
                if (gridView.IsDataRow(rowHandle))
                {
                    handlesSet.Add(rowHandle);
                }
                else if (gridView.IsGroupRow(rowHandle) && useRecordsFromSelectedGroups)
                {
                    handlesSet.UnionWith(gridView.GetChildHandlesInGroup(rowHandle));
                }
            }
            return handlesSet;            
        }

        /// <summary>
        /// Возвращает результат сравнения двух объектов для двух строк Грида.
        /// Для объектов унаследованных от IComparable, вызывается соответсвующий метод CompareTo.
        /// </summary>
        public static int CustomCompareValues(this GridView gridView, CustomColumnSortEventArgs e)
        {
            int result;

            IRestoGridRow record1 = gridView.GetRow<IRestoGridRow>(e.RowHandle1);
            IRestoGridRow record2 = gridView.GetRow<IRestoGridRow>(e.RowHandle2);

            if (record1 == null || record1.IsEmptyRecord)
            {
                result = e.SortOrder == ColumnSortOrder.Ascending ? 1 : -1;
            }
            else if (record2 == null || record2.IsEmptyRecord)
            {
                result = e.SortOrder == ColumnSortOrder.Ascending ? -1 : 1;
            }
            else
            {
                if ((e.Value1 is IComparable) && (e.Value2 is IComparable))
                {
                    result = ((e.Value1 as IComparable).CompareTo(e.Value2));
                }
                else
                {
                    string s1 = gridView.GetDisplayTextByColumnValue(e.Column, e.Value1);
                    string s2 = gridView.GetDisplayTextByColumnValue(e.Column, e.Value2);
                    result = s1.CompareTo(s2);
                }
            }

            return result;
        }
    }
}