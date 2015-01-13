using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Data;
using DevExpress.XtraGrid;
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

            var dataSource = GetDataSource() as IList;
            if (dataSource == null || !(dataSource.GetType().IsGenericType))
            {
                throw new Exception("gridView dataSource isn't List<T>");
            }

            var genericArguments = dataSource.GetType().GetGenericArguments();
            if (genericArguments.Length < 1)
            {
                return new List<int>();
            }

            var pastedData = new List<object>();

            foreach (var record in clipboardData.DataSource)
            {
                if (record.Count == 0)
                {
                    continue;
                }
                var type = instanceType ?? genericArguments[0];
                var data = CreateObject(type, record);
                pastedData.Add(data);
            }
            return PasteData(pastedData, clipboard);
        }

        #endregion

        #region Methods

        protected virtual List<int> PasteData(List<object> pastedRecords, RestoGridClipboard clipboard)
        {
            var result = new List<int>();
            var fRowIndex = gridView.FocusedRowHandle;
            
            if (fRowIndex == GridControl.NewItemRowHandle)
            {
                fRowIndex = gridView.RowCount - 1;
            }

            if (fRowIndex < 0)
            {
                fRowIndex = 0;
            }
            var dataSource = gridView.DataSource as IList;
            if (dataSource != null)
            {
                foreach (var obj in pastedRecords)
                {
                    var data = new RestoClipboardOperationInfo(RestoClipboardOperationType.Paste)
                        {
                            Item = obj
                        };
                    
                    clipboard.BeforePasteObject(data);

                    if (!data.Cancel)
                    {
                        // Так как, при обработке события AfterPasteRecord, dataSource может меняться, 
                        // устанавливаем корректный индекс перед началом вставки

                        // Из-за того что данный метод обнесен BeginDataUpdate/EndDataUpdate обновление DataSource не приводит к обновлению GridView. 
                        // Поэтому актуальный индекс получаем по DataSource
                        fRowIndex = Math.Min(fRowIndex, Math.Max(0, dataSource.Count - 1));
                        dataSource.Insert(fRowIndex, obj);
                        fRowIndex++;
                        var ind = dataSource.IndexOf(obj);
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
            var result = Activator.CreateInstance(gridDataSourceType, true);
            try
            {
                if (result is IClipboardDataRecord)
                {
                    (result as IClipboardDataRecord).ClipboardStartPasteRecord();
                }
                foreach (var element in record)
                {
                    var column = columns.Find(col => element.Key.Equals(
                                                                               col.BoundedDataId,
                                                                               StringComparison.CurrentCultureIgnoreCase));
                    if (column == null)
                    {
                        continue;
                    }
                    var fieldName = !string.IsNullOrEmpty(column.BoundedDataId) && column.Column.UnboundType != UnboundColumnType.Bound 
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
            var dataSource = gridView.DataSource;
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
            var dataType = data.GetType();
            var dataProperties = dataType.GetProperties();
            foreach (var properties in dataProperties)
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
