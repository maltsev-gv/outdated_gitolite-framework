using System;
using System.Collections.Generic;
using System.ComponentModel;
using DevExpress.Data;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Printing;
using Resto.Framework.Properties;

namespace Resto.Framework.UI.Common
{    
    [DesignTimeVisible(false), ToolboxItem(false)]
    public class RestoGridView : GridView
    {
        #region Data members

        public static string GROUP_PANEL_TEXT_DEFAULT = Resources.RestoGridViewDragColumnTitlesToGroupData;

        private readonly GridViewStateSaver stateSaver = new GridViewStateSaver();
        private bool allowCopy;
        private bool allowPaste;
        private bool allowCut;

        /// <summary>
        /// Текущая строка данных на которой находится фокус
        /// </summary>
        private object currentFocusedDataRecord;

        #endregion Data members

        #region Properties

        [Browsable(true)]
        public bool AllowCut
        {
            get { return allowCut; }
            set { allowCut = value; }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public GetActualObjectDelegate OnGetActualObject
        {
            get { return stateSaver.OnGetActualObject; }
            set { stateSaver.OnGetActualObject = value; }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public GridColumnSortInfo[] IdColumns { get; set; }

        [Browsable(true)]
        public bool AllowCopy
        {
            get { return allowCopy; }
            set { allowCopy = value; }
        }

        [Browsable(true)]
        public bool AllowPaste
        {
            get { return allowPaste; }
            set { allowPaste = value; }
        }

        #endregion Properties

        #region Events

        public event RowCellStyleEventHandler AfterRowCellStyle;

        /// <summary>
        /// Событие смены фокуса на строках данных. Предпочтительнее использовать его вместо <see cref="FocusedRowChanged"/>.
        /// Подробности в задаче RMS-41823
        /// </summary>
        public event EventHandler<FocusedDataRecordChangedEventArgs> FocusedDataRecordChanged;

        #endregion

        #region Constructor

        public RestoGridView(GridControl grid)
            : base(grid)
        {
            EndSorting += RestoGridView_EndSorting;
            EndGrouping += RestoGridView_EndGrouping;
            StartGrouping += RestoGridView_StartGrouping;
            FocusedRowChanged += RestoGridView_FocusedRowChanged;
            ColumnFilterChanged += RestoGridView_ColumnFilterChanged;
        }

        public RestoGridView() 
            : this(null)
        {
        }

        #endregion Constructor

        #region Methods

        public void RaiseAfterRowCellStyle(RowCellStyleEventArgs e)
        {
            if (AfterRowCellStyle != null)
            {
                AfterRowCellStyle(this, e);
            }
        }

        /// <summary>
        /// Оповещает подписчиков о событии <see cref="FocusedDataRecordChanged"/>
        /// </summary>
        public void RaiseFocusedDataRecordChanged(FocusedDataRecordChangedEventArgs e)
        {
            if (FocusedDataRecordChanged != null)
            {
                FocusedDataRecordChanged(this, e);
            }
        }

        protected override GridColumnCollection CreateColumnCollection()
        {
            return new RestoGridColumnCollection(this);
        }

        /// <summary>
        /// Сохраняет визуальное состояние Грида.
        /// </summary>
        private void SaveGraphicalState()
        {
            var grid = (RestoGrid)GridControl;
            if (grid != null)
            {
                grid.SaveGraphicalState();
            }            
        }
        
        /// <summary>
        /// Очищает переменную в которой было сохранено визуальное состояние Грида.
        /// </summary>
        private void ClearGraphicalState()
        {
            var grid = (RestoGrid)GridControl;
            if (grid != null)
            {
                grid.ClearGraphicalState();
            } 
        }

        /// <summary>
        /// Сохраняет визуальное состояния Грида и вызывает базовый метод BeginUpdate.
        /// </summary>
        public void BeginUpdateWithCaching()
        {
            SaveGraphicalState();
            BeginUpdate();
        }

        /// <summary>
        /// Вызывает базовый метод EndUpdate и сбрасывает визуальное состояния Грида.
        /// </summary>
        public void EndUpdateWithCaching()
        {
            EndUpdate();
            ClearGraphicalState();
           
        }

        /// <summary>
        /// Сохраняет визуальное состояния Грида и вызывает базовый метод BeginDataUpdate.
        /// </summary>
        public void BeginDataUpdateWithCaching()
        {
            SaveGraphicalState();
            BeginDataUpdate();
        }

        /// <summary>
        /// Вызывает базовый метод EndDataUpdate и сбрасывает визуальное состояния Грида.
        /// </summary>
        public void EndDataUpdateWithCaching()
        {
            EndDataUpdate();
            ClearGraphicalState();
        }

        public override void BeginDataUpdate()
        {
            base.BeginDataUpdate();

            var grid = (RestoGrid)GridControl;
            // сохраняем состояние, если это не вложенный вызов BeginDataUpdate
            if (grid != null && fLockUpdate == 1)
            {
                stateSaver.SaveState(this);
            }
        }

        protected override void EndDataUpdateCore(bool sortOnly)
        {
            base.EndDataUpdateCore(sortOnly);
            if (!sortOnly)
            {
                var grid = GridControl as RestoGrid;
                // восстанавливаем состояние, если это не вложенный вызов EndDataUpdate
                if (grid != null && fLockUpdate == 0)
                {
                    AdditionalSort();
                    stateSaver.RestoreState(this);
                }
            }
        }

        internal new void SetGridControl(GridControl grid)
        {
            base.SetGridControl(grid);
        }

        public void DoWithDataUpdate(Action action)
        {
            BeginDataUpdate();
            try
            {
                action();
                RefreshData();
            }
            finally 
            {
                EndDataUpdate();
            }
        }

        public TResult DoWithDataUpdate<TResult>(Func<TResult> action)
        {
            BeginDataUpdate();
            try
            {
                var result = action();
                RefreshData();
                return result;
            }
            finally
            {
                EndDataUpdate();
            }
        }

        protected override BaseViewPrintInfo CreatePrintInfoInstance(PrintInfoArgs args)
        {
            return new RestoGridViewPrintInfo(args);
        }

        /// <summary>
        /// Проверяет сменился ли фокус на строках данных.
        /// Если фокус сменился генерируется событие <see cref="FocusedDataRecordChanged"/> и 
        /// обновляем поле <see cref="currentFocusedDataRecord"/> 
        /// </summary>
        private void CheckChangeFocusedDataRecord(int focusedRowHandle, int prevFocusedRowHandle)
        {
            var newFocusedDataRecord = GetFocusedRow();
            if (Equals(newFocusedDataRecord, currentFocusedDataRecord))
            {
                return;
            }
            var eventArgs = new FocusedDataRecordChangedEventArgs(newFocusedDataRecord, currentFocusedDataRecord, focusedRowHandle, prevFocusedRowHandle);
            RaiseFocusedDataRecordChanged(eventArgs);
            currentFocusedDataRecord = newFocusedDataRecord;
        }

        #endregion Methods

        #region Event Handlers

        void RestoGridView_StartGrouping(object sender, EventArgs e)
        {
            //BeginDataUpdate();
        }

        void RestoGridView_EndGrouping(object sender, EventArgs e)
        {
            //EndDataUpdate();
        }

        void RestoGridView_EndSorting(object sender, EventArgs e)
        {
            // Если указана дополнительная сортировка - применяем
            if (IdColumns != null)
            {
                AdditionalSort();
            }
        }

        private void RestoGridView_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            CheckChangeFocusedDataRecord(e.FocusedRowHandle, e.PrevFocusedRowHandle);
        }

        private void RestoGridView_ColumnFilterChanged(object sender, EventArgs e)
        {
            CheckChangeFocusedDataRecord(FocusedRowHandle, FocusedRowHandle);
        }

        #endregion

        #region Implementation
        /// <summary>
        /// Проверяет корректность указателя на строку.
        /// </summary>
        /// <param name="rowHandle">Указатель.</param>
        /// <returns><c>true</c> - корректная строка, <c>false</c> - неверный указатель на строку.</returns>
        public bool IsValidDataRow(int rowHandle)
        {
            return IsValidRowHandle(rowHandle) && IsDataRow(rowHandle);
        }

        /// <summary>
        /// Проверяет корректность текущего указателя на строку.
        /// </summary>
        /// <returns><c>true</c> - корректная строка, <c>false</c> - неверный указатель на строку.</returns>
        public bool IsValidFocusedDataRow()
        {
            return IsValidDataRow(FocusedRowHandle);
        }

        public void SetIdColumns(List<GridColumnSortInfo> list)
        {
            IdColumns = list.ToArray();
            AdditionalSort();
        }

        public void SetCurrencyName(string findPattern, string currencyName)
        {
            foreach (GridColumn column in Columns)
            {
                if (!String.IsNullOrEmpty(column.Caption) && column.Caption.Contains(findPattern))
                {
                    column.Caption = String.Format(column.Caption, currencyName);
                }
            }
        }

        /// <summary>
        /// Добавляет сортировку по идентификацонным колонкам
        /// </summary>
        private void AdditionalSort()
        {
            if (IdColumns == null)
                return;

            if (IdColumns.Length > 0)
            {
                foreach (var idColumn in IdColumns)
                {
                    if (!SortedColumns.Contains(idColumn.Column))
                    {
                        SortInfo.Add(idColumn.Column, idColumn.SortOrder != ColumnSortOrder.None ?
                            idColumn.SortOrder : ColumnSortOrder.Ascending);
                    }
                }
            }
        }

        #endregion Implementation
    }
}