using System;
using System.Collections.Generic;
using DevExpress.XtraGrid.Views.Grid;
using System.Collections;
using System.Reflection;
using System.Linq;
using System.Windows.Forms;
using Resto.Framework.Common;
using System.Diagnostics.Contracts;

namespace Resto.Framework.UI.Common
{
    public class RestoGridClipboardDataLoader : IRestoClipboardDataLoader
    {
        private List<IRestoGridClipboardColumn> columns = new List<IRestoGridClipboardColumn>();
        private Type instanceType = null;

        #region IRestoClipboardDataLoader Members

        public List<object> LoadData(RestoClipboardData clipboardData, GridView gridView)
        {
            Contract.Requires(gridView != null);

            this.columns = gridView.Columns.OfType<IRestoGridClipboardColumn>().ToList();

            IList dataSource = GetDataSource(gridView) as IList;
            if (dataSource == null || !(dataSource.GetType().IsGenericType))
            {
                throw new Exception("gridView dataSource isn't List<T>");
            }

            List<object> result = new List<object>();
            Type[] genericArguments = dataSource.GetType().GetGenericArguments();
            if (genericArguments.Length < 1)
            {
                return new List<object>();
            }

            List<object> pastedData = new List<object>();

            foreach (Dictionary<string, object> record in clipboardData.DataSource)
            {
                if (record.Count == 0)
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
            }
            return pastedData;
        }

        #endregion

        private object GetDataSource(GridView gridView)
        {
            object dataSource = gridView.DataSource;
            if(dataSource is BindingSource)
            {
                return (dataSource as BindingSource).DataSource;
            }
            else
            {
                return dataSource;
            }
        }

        private object CreateObject(Type gridDataSourceType, Dictionary<string, object> record)
        {
            object result = Activator.CreateInstance(gridDataSourceType, true);
            try
            {
                if (result is IClipboardDataRecord)
                {
                    (result as IClipboardDataRecord).ClipboardStartPasteRecord();
                }
                foreach (KeyValuePair<string, object> element in record)
                {
                    IRestoGridClipboardColumn column = columns.Find(col => element.Key.Equals(
                                                                               col.BoundedDataId,
                                                                               StringComparison.CurrentCultureIgnoreCase));
                    if (column == null)
                    {
                        continue;
                    }
                    string fieldName = column.Column.FieldName;
                    if (column.AllowPaste)
                    {
                        SetValueToObject(result, element.Value, fieldName);
                    }
                }
                return result;
            }
            finally 
            {
                if(result is IClipboardDataRecord)
                {
                    (result as IClipboardDataRecord).ClipboardEndPasteRecord();
                }
            }
        }

        private void SetValueToObject(object data, object value, string fieldName)
        {
            Type dataType = data.GetType();
            PropertyInfo[] dataProperties = dataType.GetProperties();
            foreach (PropertyInfo properties in dataProperties)
            {
                if (properties.Name == fieldName && properties.CanWrite)
                {
                    properties.SetValue(data, value, null);
                    return;
                }
            }
        }

        public RestoGridClipboardDataLoader(GridView gridView, Type instanceType)
            : this()
        {
            this.instanceType = instanceType;
        }

        public RestoGridClipboardDataLoader()
        {
        }
    }
}
