using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DevExpress.Data;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraEditors.Repository;

namespace Resto.Framework.UI.Common
{
    public static class XtraGridHelper
    {
        /// <summary>
        /// Идентификатор неправильной (несуществующей) строки xtraGrid
        /// </summary>
        public const int BAD_ROW_INDEX = DataController.InvalidRow;

        /// <summary>
        /// Получить первую строку данных в группе
        /// </summary>
        /// <param name="view">View</param>
        /// <param name="groupRowInd">Группа</param>
        /// <returns>Первая строка данных</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static int GetFirstDataRowForGroup(GridView view, int groupRowInd)
        {
            if (view.IsDataRow(groupRowInd))
                return groupRowInd;

            return GetFirstDataRowForGroup(view, view.GetChildRowHandle(groupRowInd, 0));
        }

        /// <summary>
        /// Сформировать список строк-группировок из грида по заданной строке данных
        /// </summary>
        /// <param name="view">View</param>
        /// <param name="dataRowInd">Индекс строки данных</param>
        /// <param name="headerRows">Список строк-группировок (в порядке следования)</param>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static void BuildHeaderRowsFromView(GridView view, int dataRowInd,
            List<int> headerRows)
        {
            if ((view.GroupedColumns.Count == 0) || (!view.IsDataRow(dataRowInd)))
                return;

            int groupRowInd = view.GetParentRowHandle(dataRowInd);
            while (groupRowInd != BAD_ROW_INDEX)
            {
                headerRows.Insert(0, groupRowInd);
                groupRowInd = view.GetParentRowHandle(groupRowInd);
            }
        }

        /// <summary>
        /// Является ли индекс строки допустимым?
        /// </summary>
        /// <param name="view">View</param>
        /// <param name="rowInd">Индекс строки</param>
        /// <returns>true - является, false - нет</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static bool IsOutOfRangeRow(GridView view, int rowInd)
        {
            return !view.DataController.IsValidControllerRowHandle(rowInd);
        }

        /// <summary>
        /// Вычислить количество всех подчиненных строк группы
        /// </summary>
        /// <param name="view">View</param>
        /// <param name="rowInd">строка группы</param>
        /// <returns>кол-во всех подчиненных строк группы</returns>
        private static int CalcAllRowsCountInGroup(GridView view, int rowInd)
        {
            int childRowInd = view.GetChildRowHandle(rowInd, 0);
            int childRowCount = view.GetChildRowCount(rowInd);
            if (view.IsDataRow(childRowInd))
                return childRowCount + 1;

            int rowsCount = 1;
            for (int i = 0; i < childRowCount; i++)
            {
                rowsCount = rowsCount + CalcAllRowsCountInGroup(view, view.GetChildRowHandle(rowInd, i));
            }
            return rowsCount;
        }

        /// <summary>
        /// Сосчитать кол-во всех подчиненных строк. Если включен режим группировки и передана строка данных,
        /// выполняется подсчет кол-ва строк для родительской строки-группировки
        /// </summary>
        /// <param name="view">View</param>
        /// <param name="rowInd">Строка</param>
        /// <returns>кол-во подчиненных строк</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static int CalcAllRowsCount(GridView view, int rowInd)
        {
            if (view.GroupedColumns.Count == 0)
                return 1;

            if (view.IsDataRow(rowInd))
                rowInd = view.GetParentRowHandle(rowInd);

            return CalcAllRowsCountInGroup(view, rowInd);
        }

        /// <summary>
        /// Получить строку-группировку для строки данных. Если передана строка-групировка
        /// возвращается она сама
        /// </summary>
        /// <param name="view">View</param>
        /// <param name="rowInd">Строка</param>
        /// <returns>Строка-группировка</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static int GetGroupRow(GridView view, int rowInd)
        {
            if (view.IsGroupRow(rowInd))
                return rowInd;
            return view.GetParentRowHandle(rowInd);

        }

        /// <summary>
        /// Получить последнюю строку данных в гриде
        /// </summary>
        /// <param name="view">View</param>
        /// <returns>Последняя строка данных</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static int GetLastDataRowIndInGrid(GridView view)
        {
            if (view.GroupedColumns.Count == 0)
                return view.RowCount - 1;

            int rowInd = view.RowCount - 1;
            while (!view.IsDataRow(rowInd))
            {
                rowInd--;
            }
            return rowInd;
        }

        /// <summary>
        /// Является ли группа группой нижнего уровня (содержит строки данных)
        /// </summary>
        /// <param name="view">View</param>
        /// <param name="groupRowInd">Строка-группа</param>
        /// <returns>true - является, false - нет</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static bool IsBottomLevelGroup(GridView view, int groupRowInd)
        {
            if (!view.IsGroupRow(groupRowInd))
                return false;

            int firstChildRowInd = view.GetChildRowHandle(groupRowInd, 0);
            return view.IsDataRow(firstChildRowInd);
        }

        /// <summary>
        /// Получить последнюю группу нижнего уровня для заданной группы верхнего уровня
        /// </summary>
        /// <param name="view">View</param>
        /// <param name="groupRowInd">Группа верхнего уровня</param>
        /// <returns>Последняя группа нижнего уровня</returns>
        private static int GetLastBottomLevelGroup(GridView view, int groupRowInd)
        {
            if (IsBottomLevelGroup(view, groupRowInd))
                return groupRowInd;

            int childRowsCount = view.GetChildRowCount(groupRowInd);
            return GetLastBottomLevelGroup(view, view.GetChildRowHandle(groupRowInd, childRowsCount - 1));
        }

        /// <summary>
        /// Найти первую и последнюю строку данных для режима группировки
        /// </summary>
        /// <param name="view">View</param>
        /// <param name="startDataRow">Первая строка данных</param>
        /// <param name="endDataRow">Последняя строка данных</param>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static void GetDataRowBoundsForGroupMode(GridView view, ref int startDataRow, ref int endDataRow)
        {
            int groupRowInd = GetGroupRow(view, startDataRow);
            if (IsBottomLevelGroup(view, groupRowInd))
            {
                int childsRowCount = view.GetChildRowCount(groupRowInd);
                startDataRow = view.GetChildRowHandle(groupRowInd, 0);
                endDataRow = view.GetChildRowHandle(groupRowInd, childsRowCount - 1);
                return;
            }

            startDataRow = GetFirstDataRowForGroup(view, groupRowInd);
            int lastBottomLevelGroupInd = GetLastBottomLevelGroup(view, groupRowInd);
            endDataRow = view.GetChildRowHandle(lastBottomLevelGroupInd, view.GetChildRowCount(lastBottomLevelGroupInd) - 1);
       }

        public static void SetEnumLookupForColumn(GridColumn clmn, Type enumType)
        {
            if ((clmn.ColumnEdit == null) || (!(clmn.ColumnEdit is RepositoryItemImageComboBox)))
            {
                clmn.ColumnEdit = new RepositoryItemImageComboBox();
            }
            RepositoryItemImageComboBox imagesCombo = (RepositoryItemImageComboBox)clmn.ColumnEdit;
            imagesCombo.Items.Clear();
            imagesCombo.Items.AddEnum(enumType);
            ImageList images = imagesCombo.SmallImages as ImageList;
            for (int i = 0; i < imagesCombo.Items.Count; i++)
            {
                ImageComboBoxItem item = imagesCombo.Items[i];
                if ((images != null) && (i < images.Images.Count))
                {
                    item.ImageIndex = i;
                }
                item.Description = String.Empty;
            }

        }

    }


}