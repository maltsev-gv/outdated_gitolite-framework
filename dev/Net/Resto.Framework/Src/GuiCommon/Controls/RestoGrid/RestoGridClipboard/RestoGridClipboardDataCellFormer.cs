using System;
using System.Collections;
using System.Collections.Generic;
using DevExpress.Data;
using Resto.Framework.Common;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Класс отвечает за формирование данных, которые будут сохраняться из ячейки грида в Clipboard.
    /// </summary>
    public class RestoGridClipboardDataCellFormer : RestoGridClipboardDataFormer
    {
        #region Overriden Methods

        /// <summary>
        /// Формирует данные, которые будут сохраняться в Clipboard.
        /// Возвращает список пар, где key - column field name и value - объект, который находится
        /// в ячейке.
        /// </summary>
        /// <param name="index">handle строки</param>
        /// <param name="columns">колонки строки</param>
        /// <returns></returns>
        protected override List<Dictionary<string, object>> GetData(int index, List<IRestoGridClipboardColumn> columns)
        {
            List<Dictionary<string, object>> result = new List<Dictionary<string, object>>();
            RestoGridColumn column = (RestoGridColumn) gridView.FocusedColumn;

            object obj = gridView.GetRow(index);
            if (obj == null || column == null)
            {
                return result;
            }

            Dictionary<string, object> element = new Dictionary<string, object>();
            if (columns.Contains(column) && column.AllowCopy && !string.IsNullOrEmpty(column.Column.FieldName))
            {
                object fieldValue = column.Column.UnboundType == UnboundColumnType.Bound
                                        ? FillElementField(obj, column.Column.FieldName)
                                        : gridView.GetRowCellValue(index, column.Column);
                if (fieldValue != null)
                {
                    element[column.Column.FieldName] = fieldValue;
                }
            }

            if (element.Count > 0)
            {
                result.Add(element);
            }
            return result;
        }

        /// <summary>
        /// Удаляет данные из DataSource при операции Cut.
        /// </summary>
        /// <param name="selectedHandles"></param>
        /// <param name="clipboard"></param>
        protected override void RemoveDataFromDataSource(List<int> selectedHandles, RestoGridClipboard clipboard)
        {
            IList dataSource = (IList)gridView.DataSource;

            RestoGridColumn column = (RestoGridColumn)gridView.FocusedColumn;
            
            if (column != null && dataSource != null)
            {
                var data = new RestoClipboardOperationInfoCell(RestoClipboardOperationType.Cut);
                data.FocusedColumn = column;

                foreach (var i in selectedHandles)
                {
                    object row = gridView.GetRow(i);
                    if (row != null)
                    {
                        object obj = ReflectionHelper.GetProperty(row, column.FieldName);

                        data.FocusedRowHandle = i;
                        data.Item = obj;

                        clipboard.BeforeCuttingObject(data);

                        if (!data.Cancel)
                        {
                            try
                            {
                                ReflectionHelper.SetProperty(row, column.FieldName, null);
                            }
                            catch (Exception e)
                            {
                                throw new RestoException(
                                    "There are no common rule to implement this operation. Use BeforeCuttingObject event." +
                                    "Ошибка: " + e.Message);
                            }                            
                        }
                        clipboard.AfterCuttingObject(data);
                    }
                }
            }
        }

        #endregion Overriden Methods
    }
}
