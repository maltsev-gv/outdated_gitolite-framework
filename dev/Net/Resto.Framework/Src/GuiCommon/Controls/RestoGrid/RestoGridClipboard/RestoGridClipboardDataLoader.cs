using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using DevExpress.Data;
using DevExpress.XtraGrid.Views.Grid;
using JetBrains.Annotations;

namespace Resto.Framework.UI.Common
{
    public class RestoGridClipboardDataLoader : IRestoClipboardDataLoader
    {
        #region Data members

        protected List<IRestoGridClipboardColumn> columns = new List<IRestoGridClipboardColumn>();
        protected GridView gridView;
        protected readonly Type instanceType;

        #endregion Data members

        #region Constructors

        public RestoGridClipboardDataLoader(GridView gridView, Type instanceType)
            : this()
        {
            this.instanceType = instanceType;
        }

        public RestoGridClipboardDataLoader()
        {
        }

        #endregion Constructors

        #region IRestoClipboardDataLoader Members

        public List<int> LoadData(RestoClipboardData clipboardData, RestoGridClipboard clipboard, [NotNull] GridView view)
        {
            Contract.Requires(gridView != null);

            gridView = view;
            columns = gridView.Columns.OfType<IRestoGridClipboardColumn>().ToList();

            IList dataSource = GetDataSource() as IList;
            if (dataSource == null || !(dataSource.GetType().IsGenericType))
            {
                throw new Exception("gridView dataSource isn't List<T>");
            }

            Type[] genericArguments = dataSource.GetType().GetGenericArguments();
            if (genericArguments.Length < 1)
            {
                return new List<int>();
            }

            List<object> pastedData = new List<object>();

            foreach (Dictionary<string, object> record in clipboardData.DataSource)
            {
                if (record.Count == 0)
                {
                    continue;
                }
                Type type = instanceType ?? genericArguments[0];
                object data = CreateObject(type, record);
                pastedData.Add(data);
            }
            return PasteData(pastedData, clipboard);
        }

        #endregion

        #region Methods

        protected virtual List<int> PasteData(List<object> pastedRecords, RestoGridClipboard clipboard)
        {
            List<int> result = new List<int>();
            int fRowIndex = gridView.FocusedRowHandle;
            
            if (fRowIndex == DevExpress.XtraGrid.GridControl.NewItemRowHandle)
            {
                fRowIndex = gridView.RowCount - 1;
            }

            if (fRowIndex < 0)
                fRowIndex = 0;
            IList dataSource = gridView.DataSource as IList;
            if (dataSource != null)
            {
                foreach (object obj in pastedRecords)
                {
                    var data = new RestoClipboardOperationInfo(RestoClipboardOperationType.Paste);
                    
                    clipboard.BeforePasteObject(data);

                    if (!data.Cancel)
                    {
                        // Так как, при обработке события AfterPasteRecord, dataSource может меняться, 
                        // устанавливаем корректный индекс перед началом вставки
                        fRowIndex = Math.Min(fRowIndex, gridView.RowCount - 1);
                        dataSource.Insert(fRowIndex, obj);
                        fRowIndex++;
                        int ind = dataSource.IndexOf(obj);
                        if (ind > -1)
                        {
                            result.Add(ind);
                        }
                    }
                    clipboard.AfterPasteObject(obj);
                }
            }
            return result;
        }

        protected virtual object CreateObject(Type gridDataSourceType, Dictionary<string, object> record)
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
                    string fieldName = !string.IsNullOrEmpty(column.BoundedDataId) && column.Column.UnboundType != UnboundColumnType.Bound 
                                        ? column.BoundedDataId : column.Column.FieldName;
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

        private object GetDataSource()
        {
            object dataSource = gridView.DataSource;
            if (dataSource is BindingSource)
            {
                return (dataSource as BindingSource).DataSource;
            }
            else
            {
                return dataSource;
            }
        }

        private static void SetValueToObject(object data, object value, string fieldName)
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

        #endregion Methods
    }
}
