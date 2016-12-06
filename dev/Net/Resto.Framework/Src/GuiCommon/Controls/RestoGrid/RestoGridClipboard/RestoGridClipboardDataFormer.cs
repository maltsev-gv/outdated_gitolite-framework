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
        protected GridView gridView;

        #region IRestoClipboardDataFormer Members

        public virtual RestoClipboardData FormClipboardData(RestoClipboardOperationType operationType, RestoGridClipboard clipboard, 
            GridView gridView)
        {
            this.gridView = gridView;
            if (!(gridView.DataSource is IList))
                throw new Exception("DataSource must implemetnt IList interface");
            var columns = gridView.Columns.OfType<IRestoGridClipboardColumn>().ToList();
            var result = new RestoClipboardData();
            var selectedRowIndexes = new List<int>(gridView.GetSelectedRows());
            selectedRowIndexes.Sort();
            foreach (var ind in selectedRowIndexes)
            {
                var dataSourceIndex = gridView.GetDataSourceRowIndex(ind);
                if (dataSourceIndex > -1)
                {
                    result.ClipboardDataIndexes.Add(dataSourceIndex);
                }
            }

            result.DataSource = new List<Dictionary<string, object>>();
            foreach(var ind in selectedRowIndexes)
            {
                result.DataSource.AddRange(GetData(ind, columns));
            }
            if (operationType == RestoClipboardOperationType.Cut)
            {
                RemoveDataFromDataSource(selectedRowIndexes, clipboard, columns);
            }
            return result;
        }

        #endregion

        #region Methods

        protected virtual List<Dictionary<string, object>> GetData(int index, List<IRestoGridClipboardColumn> columns)
        {
            var result = new List<Dictionary<string, object>>();
            var columnFieldNames = columns.Select(column => column.FieldName).ToHashSet();
            var obj = gridView.GetRow(index);
            if (obj == null || IsEmptyRow(obj, columnFieldNames))
            {
                return result;
            }
            var element = new Dictionary<string, object>();
            foreach (var column in columns)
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

        protected virtual void RemoveDataFromDataSource(List<int> selectedHandles, RestoGridClipboard clipboard, List<IRestoGridClipboardColumn> columns)
        {
            var columnFieldNames = columns.Select(column => column.FieldName).ToHashSet();
            var dataSource = (IList)gridView.DataSource;
            IList removedData =
                selectedHandles.Select(ind => gridView.GetRow(ind)).Where(rec => rec != null && !IsEmptyRow(rec, columnFieldNames)).ToList();

            var data = new RestoClipboardOperationInfo(RestoClipboardOperationType.Cut);

            foreach (var removedObject in removedData)
            {
                data.Item = removedObject;
                clipboard.BeforeCuttingObject(data);

                if (!data.Cancel)
                {
                    dataSource.Remove(data.Item);
                }

                clipboard.AfterCuttingObject(data);
            }
            //Защита от косячного кода )
            //который позволяет удалять последнюю "пустую" строку
            if (dataSource.Count == 0
                // "защита" не нужна, если мы пользуемся нормальным человеческим new item row
                && (gridView == null || gridView.OptionsView == null || gridView.OptionsView.NewItemRowPosition == NewItemRowPosition.None))
            {
                var t = dataSource.GetType();
                if (t.IsGenericType && t.GetGenericArguments().Count() > 0)
                {
                    var genericParametr = t.GetGenericArguments()[0];
                    var constructor =
                        genericParametr.GetConstructor(
                            BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic,
                            null, Type.EmptyTypes, null);
                    if (constructor == null)
                        throw new RestoException("A class " + genericParametr.Name + " must have empty constructor");
                    var obj = constructor.Invoke(null);
                    dataSource.Add(obj);
                }
            }
        }        

        protected static object FillElementField(object source, string FieldName)
        {
            var sourceType = source.GetType();
            var sourceProperties = sourceType.GetProperties();
            var property = sourceProperties.Where(
                prop => prop.Name == FieldName && prop.CanRead).FirstOrDefault();
            if (property != null)
                return property.GetValue(source, null);
            return null;
        }

        //TODO - пока пустота определяется по полю Product.
        private static bool IsEmptyRow(object dataRow, ISet<string> columnFieldNames)
        {
            if (dataRow is IDataRowWithEmptyCheck)
            {
                return ((IDataRowWithEmptyCheck) dataRow).IsEmptyRow();
            }
            var rowType = dataRow.GetType();
            var props = rowType.GetProperties();
            foreach(var prop in props)
            {
                if (prop.Name.Equals("Product", StringComparison.CurrentCultureIgnoreCase) && columnFieldNames.Contains(prop.Name))
                {
                    return (prop.GetValue(dataRow, null) == null);
                }
            }
            return false;
        }

        #endregion Methods
    }
}
