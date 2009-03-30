using System;
using System.Collections.Generic;
using System.Text;
using DevExpress.XtraGrid.Views.Grid;
using System.Collections;
using System.Reflection;

namespace Resto.Framework.UI.Common
{
    public class RestoGridClipboardDataLoader : IRestoClipboardDataLoader
    {
        private GridView gridView = null;
        private List<RestoClipBoardGridColumn> columns = new List<RestoClipBoardGridColumn>();
        private Type instanceType = null;

        #region IRestoClipboardDataLoader Members

        public event RestoClipboardPasteRecordDelegate PasteRecord;

        public List<int> LoadData(RestoClipboardData clipboardData,GridView gridView)
        {
            this.gridView = gridView;
            this.columns = RestoClipBoardGridColumn.CreateColumns(gridView.Columns);
            if (!(gridView.DataSource.GetType().IsGenericType))
                throw new Exception("gridView dataSource isn't List<T>");
            List<int> result = new List<int>();
            Type[] genericArguments = gridView.DataSource.GetType().GetGenericArguments();
            if (genericArguments.Length < 1)
                return new List<int>();
            
            IList dataSource = (IList)gridView.DataSource;
            IList pastedData = new List<object>();
            int fRowIndex = gridView.FocusedRowHandle;
            if (fRowIndex < 0)
                fRowIndex = 0;

            foreach (Dictionary<string, object> record in clipboardData.DataSource)
            {
                if(record.Count == 0)
                {
                    continue;
                }
                Type type = instanceType;
                if (type == null)
                {
                    type = genericArguments[0];
                }
                object data = CreateObject(type, record);
                pastedData.Add(data);
                dataSource.Insert(fRowIndex, data);
                fRowIndex++;
                if (PasteRecord != null)
                    PasteRecord(data);
            }

            foreach (object data in pastedData)
            {
                int ind = dataSource.IndexOf(data);
                if (ind > -1)
                    result.Add(ind);
            }
            gridView.RefreshData();
            return result;
        }

        #endregion

        private object CreateObject(Type gridDataSourceType,Dictionary<string,object> record)
        {
            object result = Activator.CreateInstance(gridDataSourceType,true);
            foreach (KeyValuePair<string, object> element in record)
            {
                RestoClipBoardGridColumn column = columns.Find(col => element.Key.Equals(
                    col.BoundedDataId,StringComparison.CurrentCultureIgnoreCase));
                if (column == null)
                    continue;
                string fieldName = column.Column.FieldName;
                if(column.AllowPaste)
                    SetValueToObject(result, element.Value, fieldName);
            }
            return result;
        }

        private void SetValueToObject(object data, object value, string fieldName)
        {
            Type dataType = data.GetType();
            PropertyInfo[] dataProperties = dataType.GetProperties();
            foreach (PropertyInfo properties in dataProperties)
                if (properties.Name == fieldName && properties.CanWrite)
                {
                    properties.SetValue(data, value, null);
                    return;
                }
        }

        public RestoGridClipboardDataLoader(GridView gridView, Type instanceType)
            : this()
        {
            this.instanceType = instanceType;
        }

        public RestoGridClipboardDataLoader()
        {
            //this.gridView = gridView;
        }
    }
}
