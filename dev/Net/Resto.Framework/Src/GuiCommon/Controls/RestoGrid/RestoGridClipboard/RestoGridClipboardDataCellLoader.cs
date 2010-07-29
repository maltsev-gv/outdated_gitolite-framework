using System;
using System.Collections;
using System.Collections.Generic;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Класс отвечает за формирование данных, которые будут вставляться в ячейку грида из Clipboard.
    /// </summary>
    public class RestoGridClipboardDataCellLoader : RestoGridClipboardDataLoader
    {
        #region Overriden methods

        /// <summary>
        /// Возвращает объект, который будет вставляться в ячейку грида.
        /// </summary>
        /// <param name="gridDataSourceType">тип DataSource данных для грида</param>
        /// <param name="record">map откуда извлекается информация для Copy/Paste</param>
        /// <returns></returns>
        protected override object CreateObject(Type gridDataSourceType, Dictionary<string, object> record)
        {
            object result = Activator.CreateInstance(gridDataSourceType, true);
            try
            {
                if (result is IClipboardDataRecord)
                {
                    (result as IClipboardDataRecord).ClipboardStartPasteRecord();
                }

                RestoGridColumn column = (RestoGridColumn) gridView.FocusedColumn;

                if (column != null && column.AllowPaste)
                {
                    foreach (KeyValuePair<string, object> element in record)
                    {
                        result = element.Value;
                    }
                }
                return result;
            }
            finally
            {
                if (result is IClipboardDataRecord)
                {
                    (result as IClipboardDataRecord).ClipboardEndPasteRecord();
                }
            }
        }

        /// <summary>
        /// Вставляет объект(ы) в грид.
        /// </summary>
        /// <param name="pastedRecords">объект(ы), для вставки в грид</param>
        /// <param name="clipboard"></param>
        /// <returns></returns>
        protected override List<int> PasteData(List<object> pastedRecords, RestoGridClipboard clipboard)
        {
            List<int> result = new List<int>();
            IList dataSource = gridView.DataSource as IList;            

            if (dataSource != null && gridView.IsValidRowHandle(gridView.FocusedRowHandle)
                && gridView.FocusedColumn != null)
            {
                var data = new RestoClipboardOperationInfoCell(RestoClipboardOperationType.Paste);
                data.FocusedColumn = gridView.FocusedColumn;
                data.FocusedRowHandle = gridView.FocusedRowHandle;

                Type[] genericArguments = dataSource.GetType().GetGenericArguments();

                foreach (object obj in pastedRecords)
                {
                    data.Item = obj;
                    clipboard.BeforePasteObject(data);

                    if(!data.Cancel)
                    {
                        Type type = instanceType ?? genericArguments[0];

                        if (type.GetProperty(gridView.FocusedColumn.FieldName).PropertyType == data.Item.GetType())
                        {
                            ReflectionHelper.SetProperty(
                                dataSource[gridView.GetDataSourceRowIndex(gridView.FocusedRowHandle)],
                                gridView.FocusedColumn.FieldName, data.Item);
                        }

                        result.Add(gridView.GetDataSourceRowIndex(gridView.FocusedRowHandle));
                    }
                    clipboard.AfterPasteObject(obj);
                }
            }
            return result;
        }

        #endregion Overriden methods
    }
}
