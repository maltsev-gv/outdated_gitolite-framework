using System;
using System.Collections.Generic;
using System.Text;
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
        private GridView gridView = null;

        protected virtual List<Dictionary<string, object>> FormClipboardData(IList data,
            List<RestoClipBoardGridColumn> columns)
        {
            List<Dictionary<string, object>> result = new List<Dictionary<string, object>>();
            foreach (object obj in data)
            {
                if (IsEmptyRow(obj))
                {
                    continue;
                }
                Dictionary<string, object> element = new Dictionary<string, object>();
                foreach (RestoClipBoardGridColumn column in columns)
                {
                    if (column.AllowCopy && column.Column.FieldName != "" &&
                        column.BoundedDataId != null && column.Column.UnboundType == UnboundColumnType.Bound)
                    {
                        object fieldValue = FillElementField(obj, column.Column.FieldName);
                        if (fieldValue != null)
                        {
                            element[column.BoundedDataId] = fieldValue;
                        }
                    }
                }
                if (element.Count > 0)
                {
                    result.Add(element);
                }
            }
            return result;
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
            int[] selectedRowIndexes = gridView.GetSelectedRows();
            IList selectedSource = new List<object>();
            IList gridDataSource = (IList) gridView.DataSource;
            foreach (int ind in selectedRowIndexes)
            {
                int dataSourceIndex = gridView.GetDataSourceRowIndex(ind);
                if (dataSourceIndex > -1)
                {
                    result.ClipboardDataIndexes.Add(dataSourceIndex);
                    selectedSource.Add(gridDataSource[dataSourceIndex]);
                }
            }
            if (operationType == RestoClipboardOperationType.Cut)
            {
                RemoveRowsFromDataSource(selectedSource);
            }
            result.DataSource = FormClipboardData(selectedSource, columns);
            return result;
        }

        #endregion

        private void RemoveRowsFromDataSource(IList removedObjects)
        {
            IList dataSource = (IList)gridView.DataSource;
            foreach (object obj in removedObjects)
                if(!IsEmptyRow(obj))
                    dataSource.Remove(obj);
            if (dataSource.Count == 0)
            {
                Type t = dataSource.GetType();
                if (t.IsGenericType)
                {
                    Type genericParametr = t.GetGenericArguments()[0];
                    ConstructorInfo constructor = genericParametr.GetConstructor(BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic,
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
