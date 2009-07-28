using System;
using System.Collections.Generic;
using System.Collections;
using System.Reflection;
using DevExpress.XtraGrid.Views.Grid;
using System.Linq;
using Resto.Framework.Common;
using DevExpress.Data;

namespace Resto.Framework.UI.Common
{
    public class RestoGridClipboardDataFormer : IRestoClipboardDataFormer
    {
        protected GridView gridView = null;

        protected virtual List<Dictionary<string, object>> GetRowData(int index, List<RestoClipBoardGridColumn> columns)
        {
            List<Dictionary<string, object>> result = new List<Dictionary<string, object>>();
            object obj = gridView.GetRow(index);
            if (obj == null || IsEmptyRow(obj))
            {
                return result;
            }
            Dictionary<string, object> element = new Dictionary<string, object>();
            foreach (RestoClipBoardGridColumn column in columns)
            {
                if (!column.AllowCopy || string.IsNullOrEmpty(column.Column.FieldName) ||
                    string.IsNullOrEmpty(column.BoundedDataId))
                {
                    continue;
                }
                object fieldValue;
                if(column.Column.UnboundType == UnboundColumnType.Bound)
                {
                    fieldValue = FillElementField(obj, column.Column.FieldName);
                }
                else
                {
                    fieldValue = gridView.GetRowCellValue(index, column.Column);
                }
                if (fieldValue != null)
                {
                    element[column.BoundedDataId] = fieldValue;
                }
            }
            if (element.Count > 0)
            {
                result.Add(element);
            }
            return result;
        }

        private object FillElementField(object source, string FieldName)
        {
            Type sourceType = source.GetType();
            PropertyInfo[] sourceProperties = sourceType.GetProperties();
            PropertyInfo property = sourceProperties.Where(
                prop => prop.Name == FieldName && prop.CanRead).FirstOrDefault();
            if (property != null)
                return property.GetValue(source, null);
            return null;
        }

        //TODO - пока пустота определяется по полю Product.
        private bool IsEmptyRow(object dataRow)
        {
            Type rowType = dataRow.GetType();
            PropertyInfo[] props = rowType.GetProperties();
            foreach(PropertyInfo prop in props)
            {
                if (prop.Name.Equals("Product", StringComparison.CurrentCultureIgnoreCase))
                {
                    return (prop.GetValue(dataRow, null) == null);
                }
            }
            return false;
        }

        #region IRestoClipboardDataFormer Members

        public RestoClipboardData FormClipboardData(RestoClipboardOperationType operationType,
            GridView gridView)
        {
            this.gridView = gridView;
            if (!(gridView.DataSource is IList))
                throw new Exception("DataSource must implemetnt IList interface");
            List<RestoClipBoardGridColumn> columns = new List<RestoClipBoardGridColumn>();
            if (gridView.Columns is RestoGridColumnCollection)
            {
                columns = RestoClipBoardGridColumn.CreateColumns((RestoGridColumnCollection)
                                                                 gridView.Columns);
            }
            else if (gridView.Columns is RestoBandedGridColumnCollection)
            {
                columns = RestoClipBoardGridColumn.CreateColumns((RestoBandedGridColumnCollection)
                                                                 gridView.Columns);
            }
            else
            {
                throw new Exception(
                    @"Columns must inherits from RestoBandedGridColumnCollection or from RestoGridColumnCollection");
            }
            RestoClipboardData result = new RestoClipboardData();
            List<int> selectedRowIndexes = new List<int>(gridView.GetSelectedRows());
            IList gridDataSource = (IList) gridView.DataSource;
            foreach (int ind in selectedRowIndexes)
            {
                int dataSourceIndex = gridView.GetDataSourceRowIndex(ind);
                if (dataSourceIndex > -1)
                {
                    result.ClipboardDataIndexes.Add(dataSourceIndex);
                }
            }

            result.DataSource = new List<Dictionary<string, object>>();
            foreach(int ind in selectedRowIndexes)
            {
                result.DataSource.AddRange(GetRowData(ind, columns));
            }
            if (operationType == RestoClipboardOperationType.Cut)
            {
                RemoveRowsFromDataSource(selectedRowIndexes);
            }
            return result;
        }

        #endregion

        private void RemoveRowsFromDataSource(List<int> selectedIndexes)
        {
            IList dataSource = (IList)gridView.DataSource;
            gridView.BeginUpdate();
            List<object> removedObjects =
                selectedIndexes.Select(ind => gridView.GetRow(ind)).Where(rec => rec != null && !IsEmptyRow(rec)).ToList();
            foreach (object removedObject in removedObjects)
            {
                dataSource.Remove(removedObject);
            }
            gridView.EndUpdate();
            //Защита от косячного кода )
            //который позволяет удалять последнюю "пустую" строку
            if (dataSource.Count == 0)
            {
                Type t = dataSource.GetType();
                if (t.IsGenericType && t.GetGenericArguments().Count() > 0)
                {
                    Type genericParametr = t.GetGenericArguments()[0];
                    ConstructorInfo constructor =
                        genericParametr.GetConstructor(
                            BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic,
                            null, Type.EmptyTypes, null);
                    if (constructor == null)
                        throw new RestoException("A class " + genericParametr.Name + " must have empty constructor");
                    //object data = Activator.CreateInstance(genericParametr);
                    object data = constructor.Invoke(null);
                    dataSource.Add(data);
                }
            }

            gridView.RefreshData();
            gridView.ClearSelection();
        }

        public RestoGridClipboardDataFormer()
        {
        }
    }
}
