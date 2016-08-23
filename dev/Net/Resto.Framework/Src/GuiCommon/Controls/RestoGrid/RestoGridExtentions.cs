using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;

using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using JetBrains.Annotations;
using Resto.Framework.Data;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Класс расширения для <see cref="GridView"/> DevExpress
    /// </summary>
    public static class RestoGridExtentions
    {
        #region Fields

        public static readonly Color ColorNegative = Color.Red;
        public static readonly Color ColorDeleted = Color.Gray;
        public static readonly Color ColorRegular = Color.Black;
        public static readonly Color ColorNotInPeriod = Color.FromArgb(255, 100, 100, 100);

        #endregion

        #region Methods

        /// <summary>
        /// Установить выделение записи соответствующих данных
        /// </summary>
        public static void SelectRow<T>(this GridView view, T value) where T : class
        {
            if (view == null || view.DataSource == null || value == null)
            {
                return;
            }

            int rowHandle = view.DataController.FindRowByRowValue(value);

            if (rowHandle < 0)
            {
                return;
            }

            view.ClearSelection();
            view.SelectRow(rowHandle);
            view.FocusedRowHandle = rowHandle;
            view.MakeRowVisible(rowHandle, false);
        }

        /// <summary>
        /// Подсчет количества групп в таблице
        /// </summary>
        public static int GetGroupRowsCount(this GridView gridView)
        {
            if (gridView == null)
            {
                return 0;
            }

            var ind = -1;
            var count = 0;
            while (gridView.IsValidRowHandle(ind))
            {
                ind--;
                count++;
            }

            return count;
        }

        /// <summary>
        /// Выделение строк с раскрытием (при необходимости)
        /// </summary>
        public static void SelectRowsWithExpand(this GridView gridView, List<int> rowsToSelect)
        {
            foreach (var ind in rowsToSelect)
            {
                var parentHandle = gridView.GetParentRowHandle(ind);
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
            var parentRowHandle = gridView.GetParentRowHandle(groupRowHandle);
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

            var parent = rowHandle;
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

            return gridView.GetChildHandlesInGroup(groupRowHandle).Select(gridView.GetRow<T>);
        }

        /// <summary>
        /// Формирование списка индексов дочерних элементов в группе
        /// </summary>
        public static IEnumerable<int> GetChildHandlesInGroup(this GridView gridView, int groupRowHandle)
        {
            var childCount = gridView.GetChildRowCount(groupRowHandle);
            for (var i = 0; i < childCount; i++)
            {
                var childHandle = gridView.GetChildRowHandle(groupRowHandle, i);
                if (!gridView.IsGroupRow(childHandle))
                {
                    yield return childHandle;
                }
                else
                {
                    foreach (var handle in gridView.GetChildHandlesInGroup(childHandle))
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
        [CanBeNull]
        public static T GetRow<T>(this GridView gridView, int rowHandle) where T : class
        {
            Contract.Requires(gridView != null);

            if (gridView.IsDataRow(rowHandle) || gridView.IsNewItemRow(rowHandle))
            {
                return (T)gridView.GetRow(rowHandle);
            }

            return null;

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
            var handles = gridView.GetSelectedRowHandles(true);

            return handles.Select(gridView.GetRow<T>);
        }

        /// <summary>
        /// Возвращает список записей, выделенных строк.
        /// </summary>
        /// <typeparam name="T">Тип данных, возвращаемых записей.</typeparam>
        public static IEnumerable<T> GetSelectedRecords<T>(this GridView gridView) where T : class
        {
            var handles = gridView.GetSelectedRowHandles(false);

            return handles.Select(gridView.GetRow<T>);
        }

        /// <summary>
        /// Формирование списка индексов выделенных элементов
        /// </summary>
        /// <param name="gridView">Таблица</param>
        /// <param name="useRecordsFromSelectedGroups">true: включать в результат row-группу</param>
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
        /// Возвращает результат сравнения двух объектов для двух видимых строк Грида.
        /// Для объектов унаследованных от IComparable, вызывается соответсвующий метод CompareTo.
        /// </summary>
        public static int CustomCompareValues(this GridView gridView, CustomColumnSortEventArgs e)
        {
            int result;

            var record1 = (IRestoGridRow)e.RowObject1;
            var record2 = (IRestoGridRow)e.RowObject2;

            if (TryCustomCompareValues(record1, record2, e.Value1, e.Value2, e.SortOrder, out result))
            {
                return result;
            }
            var s1 = gridView.GetDisplayTextByColumnValue(e.Column, e.Value1);
            var s2 = gridView.GetDisplayTextByColumnValue(e.Column, e.Value2);

            return String.Compare(s1, s2, StringComparison.Ordinal);
        }

        /// <summary>
        /// Возвращает результат сравнения двух объектов для двух строк Грида.
        /// Для объектов унаследованных от IComparable, вызывается соответсвующий метод CompareTo.
        /// </summary>
        public static int CustomCompareValues(this GridView gridView, IRestoGridRow record1, IRestoGridRow record2, object value1, object value2, ColumnSortOrder order)
        {
            int result;

            if (TryCustomCompareValues(record1, record2, value1, value2, order, out result))
            {
                return result;
            }
            var s1 = value1.ToString();
            var s2 = value2.ToString();

            return String.Compare(s1, s2, StringComparison.Ordinal);
        }

        /// <summary>
        /// Сравнение 2-х записей (встроенный механизм)
        /// </summary>
        private static bool TryCustomCompareValues(IRestoGridRow record1, IRestoGridRow record2, object value1, object value2, ColumnSortOrder order, out int result)
        {
            var success = true;
            result = 0;

            if (record1 == null || record1.IsEmptyRecord)
            {
                result = order == ColumnSortOrder.Ascending ? 1 : -1;
            }
            else if (record2 == null || record2.IsEmptyRecord)
            {
                result = order == ColumnSortOrder.Ascending ? -1 : 1;
            }
            else
            {
                if ((value1 is IComparable) && (value2 is IComparable))
                {
                    result = ((value1 as IComparable).CompareTo(value2));
                }
                else
                {
                    success = false;
                }
            }
            return success;
        }

        /// <summary>
        /// Выделение строк с удаленными позициями
        /// </summary>
        /// <param name="appearance">Конфигурация стиля</param>
        /// <param name="condition">true: применять трансформацию текста</param>
        public static void StrikeOutIf(this AppearanceObject appearance, bool condition)
        {
            if (condition)
            {
                appearance.Font = new Font(appearance.Font, appearance.Font.Style | FontStyle.Strikeout);
                if (appearance.ForeColor != ColorNegative)
                {
                    appearance.ForeColor = ColorDeleted;
                }
            }
        }

        /// <summary>
        /// Выделение (зачёркивание) строк с удаленными позициями
        /// </summary>
        /// <param name="e">Конфигурация стиля ячейки</param>
        /// <param name="condition">true: применять трансформацию текста</param>
        public static void StrikeOutIf(this RowCellCustomDrawEventArgs e, bool condition)
        {
            e.Appearance.StrikeOutIf(condition);
        }

        /// <summary>
        /// Выделение (зачёркивание) строк с удаленными позициями
        /// </summary>
        /// <param name="e">Конфигурация стиля ячейки</param>
        /// <param name="condition">true: применять трансформацию текста</param>
        public static void StrikeOutIf(this RowCellStyleEventArgs e, bool condition)
        {
            e.Appearance.StrikeOutIf(condition);
        }

        /// <summary>
        /// Обёртка над <see cref="StrikeOutIf(DevExpress.Utils.AppearanceObject,bool)"/> - зачёркивает
        /// ячейку грида, если переданный <paramref name="deletable"/> удалён
        /// </summary>
        public static void StrikeOutDeletable(this RowCellCustomDrawEventArgs e, IDeletable deletable)
        {
            e.StrikeOutIf(e.NeedStrikeOut(deletable));
        }

        /// <summary>
        /// Обёртка над <see cref="StrikeOutIf(DevExpress.Utils.AppearanceObject,bool)"/> - зачёркивает
        /// ячейку грида, если переданный <paramref name="deletable"/> удалён
        /// </summary>
        public static void StrikeOutDeletable(this RowCellStyleEventArgs e, IDeletable deletable)
        {
            e.StrikeOutIf(e.NeedStrikeOut(deletable));
        }

        /// <summary>
        /// Возвращает <c>true</c>, если переданный <paramref name="deletable"/> удалён.
        /// Используется в методе <see cref="StrikeOutIf(DevExpress.Utils.AppearanceObject,bool)"/> для
        /// зачёркивания всей строки грида
        /// </summary>
        /// <remarks>Параметр <paramref name="e"/> в методе нигде не используется, он нужен только для сходства
        /// сигнатуры данного метода с сигнатурой перегрузки, принимающей колонку грида</remarks>
        public static bool NeedStrikeOut(this RowCellCustomDrawEventArgs e, IDeletable deletable)
        {
            return deletable != null && deletable.Deleted;
        }

        /// <summary>
        /// Возвращает <c>true</c>, если переданный <paramref name="deletable"/> удалён.
        /// Используется в методе <see cref="StrikeOutIf(DevExpress.Utils.AppearanceObject,bool)"/> для
        /// зачёркивания всей строки грида
        /// </summary>
        /// <remarks>Параметр <paramref name="e"/> в методе нигде не используется, он нужен только для сходства
        /// сигнатуры данного метода с сигнатурой перегрузки, принимающей колонку грида</remarks>
        public static bool NeedStrikeOut(this RowCellStyleEventArgs e, IDeletable deletable)
        {
            return deletable != null && deletable.Deleted;
        }

        /// <summary>
        /// Возвращает <c>true</c>, если переданный <paramref name="deletable"/> удалён, и e.Column совпадает
        /// с переданной колонкой <paramref name="column"/>
        /// Используется в методе <see cref="StrikeOutIf(DevExpress.Utils.AppearanceObject,bool)"/> для
        /// зачёркивания отдельных ячеек грида
        /// </summary>
        public static bool NeedStrikeOut(this RowCellCustomDrawEventArgs e, IDeletable deletable, GridColumn column)
        {
            return column != null && e.Column.FieldName == column.FieldName && e.NeedStrikeOut(deletable);
        }

        /// <summary>
        /// Возвращает <c>true</c>, если переданный <paramref name="deletable"/> удалён, и e.Column совпадает
        /// с переданной колонкой <paramref name="column"/>
        /// Используется в методе <see cref="StrikeOutIf(DevExpress.Utils.AppearanceObject,bool)"/> для
        /// зачёркивания отдельных ячеек грида
        /// </summary>
        public static bool NeedStrikeOut(this RowCellStyleEventArgs e, IDeletable deletable, GridColumn column)
        {
            return column != null && e.Column.FieldName == column.FieldName && e.NeedStrikeOut(deletable);
        }

        /// <summary>
        /// Добавляет стиль к шрифту. При этом уже назначенные стили не затрагиваются.
        /// </summary>
        public static void AddStyle(this RowCellStyleEventArgs e, FontStyle style)
        {
            e.Appearance.AddStyle(style);
        }

        /// <summary>
        /// Добавляет стиль к шрифту. При этом уже назначенные стили не затрагиваются.
        /// </summary>
        public static void AddStyle(this AppearanceObject appearance, FontStyle style)
        {
            appearance.Font = new Font(appearance.Font, appearance.Font.Style | style);
        }

        /// <summary>
        /// Возвращает указатель на последнюю видимую строку таблицы
        /// </summary>
        /// <returns>Указатель на последнюю строку либо -1</returns>
        public static int GetLatRowHandle(this GridView gridView)
        {
            var viewInfo = gridView.GetViewInfo() as GridViewInfo;
            if (viewInfo == null || viewInfo.RowsInfo == null || viewInfo.RowsInfo.Count == 0)
            {
                return -1;
            }
            return viewInfo.RowsInfo[viewInfo.RowsInfo.Count - 1].RowHandle;
        }

        public static void SetFocusedRow(this GridView gridView, int rowHandle)
        {
            gridView.FocusedRowHandle = gridView.IsValidRowHandle(rowHandle) ? rowHandle : gridView.GetLatRowHandle();
        }

        /// <summary>
        /// Обновляет текст панели группировки.
        /// </summary>
        public static void UpdateGroupPanelText(this GridView gridView)
        {
            RestoGrid.UpdateGroupPanelText(gridView);
        }

        /// <summary>
        /// Проверяет сменился ли фокус на строках данных.
        /// Если фокус сменился генерируется событие <see cref="FocusedDataRecordChanged"/> и 
        /// обновляем поле <see cref="currentFocusedDataRecord"/> 
        /// </summary>
        internal static void CheckChangeFocusedDataRecord(this GridView gridView, object focusedDataRecord,
            object prevFocusedDataRecord, int focusedRowHandle, int prevFocusedRowHandle, 
            Action<FocusedDataRecordChangedEventArgs> raiseEvent, [NotNull] Action<object> updateCurrentRecord)
        {
            if (Equals(focusedDataRecord, prevFocusedDataRecord))
            {
                return;
            }
            var eventArgs = new FocusedDataRecordChangedEventArgs(focusedDataRecord, prevFocusedDataRecord, focusedRowHandle, prevFocusedRowHandle);
            if (raiseEvent != null)
            {
                raiseEvent(eventArgs);
            }
            updateCurrentRecord(focusedDataRecord);
        }

        #endregion
    }
}