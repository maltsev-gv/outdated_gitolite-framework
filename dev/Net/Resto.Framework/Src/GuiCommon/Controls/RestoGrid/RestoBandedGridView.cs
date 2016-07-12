using System;
using System.ComponentModel;
using System.Windows.Forms;

using DevExpress.Data;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.BandedGrid;
using DevExpress.XtraGrid.Views.BandedGrid.ViewInfo;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Printing;

// ReSharper disable CheckNamespace
namespace Resto.Framework.UI.Common
// ReSharper restore CheckNamespace
{
    /// <summary>
    /// Наследник <see cref="GridControl"/> в реализации Айко
    /// </summary>
    public class RestoBandedGridView : BandedGridView
    {
        #region Fields

        /// <summary>
        /// Текущая строка данных на которой находится фокус
        /// </summary>
        private object currentFocusedDataRecord;

        #endregion

        #region Constructors

        public RestoBandedGridView()
        {
            MouseDown += RestoBandedGridView_MouseDown;
            EndGrouping += RestoBandedGridView_EndGrouping;
            FocusedRowChanged += RestoGridView_FocusedRowChanged;
            ColumnFilterChanged += RestoGridView_ColumnFilterChanged;
        }

        #endregion

        #region Events

        /// <summary>
        /// Событие смены фокуса на строках данных. Предпочтительнее использовать его вместо <see cref="FocusedRowChanged"/>.
        /// Подробности в задаче RMS-41823
        /// </summary>
        public event EventHandler<FocusedDataRecordChangedEventArgs> FocusedDataRecordChanged;

        #endregion

        #region Properties

        /// <summary>
        /// Разрешена сортировка
        /// </summary>
        [Browsable(true)]
        [DefaultValue(false)]
        [Description("Разрешена сортировка")]
        [Category("Айко")]
        public bool SupportSorting { get; set; }

        /// <summary>
        /// Разрешена встроеннная операция Copy
        /// </summary>
        [Browsable(true)]
        [DefaultValue(false)]
        [Description("Разрешена встроеннная операция Copy")]
        [Category("Айко")]
        public bool AllowCopy { get; set; }

        /// <summary>
        /// Разрешена встроеннная операция Paste
        /// </summary>
        [Browsable(true)]
        [DefaultValue(false)]
        [Description("Разрешена встроеннная операция Paste")]
        [Category("Айко")]
        public bool AllowPaste { get; set; }

        /// <summary>
        /// Разрешена встроеннная операция Cut
        /// </summary>
        [Browsable(true)]
        [DefaultValue(false)]
        [Description("Разрешена встроеннная операция Cut")]
        [Category("Айко")]
        public bool AllowCut { get; set; }

        #endregion

        #region Methods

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

        /// <summary>
        /// Создание коллекции колонок (нужно переопределять по правилам DevExpress при реализации собственного наследника BandedGridView)
        /// </summary>
        protected override GridColumnCollection CreateColumnCollection()
        {
            return new RestoBandedGridColumnCollection(this);
        }

        /// <summary>
        /// Замена в заголовках Band-ов названий валют на конкретные значения
        /// </summary>
        public void SetCurrencyName(string findPattern, string currencyName)
        {
            SetCurrencyNameInternal(Bands, findPattern, currencyName);
        }

        /// <summary>
        /// Замена в заголовках Band-ов названий валют на конкретные значения
        /// </summary>
        private void SetCurrencyNameInternal(GridBandCollection bandCollection, string findPattern, string currencyName)
        {
            foreach (GridBand band in bandCollection)
            {
                if (!String.IsNullOrEmpty(band.Caption) && band.Caption.Contains(findPattern))
                {
                    band.Caption = String.Format(band.Caption, currencyName);
                }
                if (band.Children != null && band.Children.Count != 0)
                {
                    SetCurrencyNameInternal(band.Children, findPattern, currencyName);
                }
            }
        }

        protected override BaseViewPrintInfo CreatePrintInfoInstance(PrintInfoArgs args)
        {
            return new RestoBandedGridViewPrintInfo(args);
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

        #endregion

        #region Event Handlers

        /// <summary>
        /// Обработка события "MouseDown" (для встроенной сортировки <see cref="SupportSorting"/>)
        /// </summary>
        private void RestoBandedGridView_MouseDown(object sender, MouseEventArgs e)
        {
            if (!SupportSorting)
            {
                return;
            }

            var hi = CalcHitInfo(e.Location);
            if (hi.HitTest == BandedGridHitTest.Band && Columns != null && hi.Band != null && hi.Band.Columns.Count > 0)
            {
                var currentSortOrder = hi.Band.Columns[0].SortOrder;
                for (var i = 0; i < Columns.Count; i++)
                {
                    Columns[i].SortOrder = ColumnSortOrder.None;
                }
                var newSortOrder = currentSortOrder == ColumnSortOrder.Ascending ? ColumnSortOrder.Descending : ColumnSortOrder.Ascending;
                for (var i = 0; i < hi.Band.Columns.Count; i++)
                {
                    hi.Band.Columns[i].SortOrder = newSortOrder;
                }

                BeginSort();
                EndSort();
            }
        }

        /// <summary>
        /// После переноса колонок в GroupPanel они не удаляются из текущего вида
        /// Решение: Скрывать колонки после окончания группировки
        /// </summary>
        /// <remarks>
        /// http://www.devexpress.com/Support/Center/Question/Details/A2282
        /// </remarks>
        private void RestoBandedGridView_EndGrouping(object sender, EventArgs e)
        {
            foreach (BandedGridColumn column in GroupedColumns)
            {
                column.OwnerBand = null;
            }
        }

        private void RestoGridView_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            CheckChangeFocusedDataRecord(e.FocusedRowHandle, e.PrevFocusedRowHandle);
        }

        private void RestoGridView_ColumnFilterChanged(object sender, EventArgs eventArgs)
        {
            CheckChangeFocusedDataRecord(FocusedRowHandle, FocusedRowHandle);
        }

        #endregion
    }
}