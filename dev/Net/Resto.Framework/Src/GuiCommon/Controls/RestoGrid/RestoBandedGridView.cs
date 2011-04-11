using System;
using System.ComponentModel;
using System.Windows.Forms;
using DevExpress.Data;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Registrator;
using DevExpress.XtraGrid.Views.BandedGrid;
using DevExpress.XtraGrid.Views.BandedGrid.ViewInfo;
using DevExpress.XtraGrid.Views.Base;

namespace Resto.Framework.UI.Common
{
    public class RestoBandedGridView : BandedGridView
    {
        private bool allowCopy;
        private bool allowPaste;
        private bool allowCut;
        private bool supportSorting;

        public RestoBandedGridView()
        {
            supportSorting = false;
            FocusedColumnChanged += RestoBandedGridView_FocusedColumnChanged;
            MouseDown += RestoBandedGridView_MouseDown;
        }

        #region Properties
        [Browsable(true)]
        public bool SupportSorting
        {
            get { return supportSorting; }
            set { supportSorting = value; }
        }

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

        [Browsable(true)]
        public bool AllowCut
        {
            get { return allowCut; }
            set { allowCut = value; }
        }
        #endregion

        #region Public Methods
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

        public void SetCurrencyName(string findPattern, string currencyName)
        {
            SetCurrencyNameInternal(Bands,findPattern,currencyName);
        }
        #endregion

        private void RestoBandedGridView_MouseDown(object sender, MouseEventArgs e)
        {
            if(!supportSorting)
            {
                return;
            }
            
            BandedGridHitInfo hi = CalcHitInfo(e.Location);
            if (hi.HitTest == BandedGridHitTest.Band && Columns!=null && hi.Band != null && hi.Band.Columns.Count > 0)
            {
                ColumnSortOrder currentSortOrder = hi.Band.Columns[0].SortOrder;
                for (int i = 0; i < Columns.Count; i++)
                {
                    Columns[i].SortOrder = ColumnSortOrder.None;
                }
                ColumnSortOrder newSortOrder = currentSortOrder == ColumnSortOrder.Ascending ? ColumnSortOrder.Descending : ColumnSortOrder.Ascending;
                for (int i = 0; i < hi.Band.Columns.Count; i++)
                {
                    hi.Band.Columns[i].SortOrder = newSortOrder;
                }

                BeginSort();
                EndSort();
            }
        }

        private void RestoBandedGridView_FocusedColumnChanged(object sender, FocusedColumnChangedEventArgs e)
        {
            //GridViewInfo info = this.GetViewInfo() as GridViewInfo;
            //if (this.FocusedColumn != null && this.FocusedRowHandle >= 0)
            //{
            //    GridCellInfo cell = info.GetGridCellInfo(this.FocusedRowHandle,
            //                                             this.FocusedColumn.AbsoluteIndex);
            //    if (cell != null && !cell.ColumnInfo.Column.ReadOnly)
            //    {
            //        this.ActivateEditor(cell);
            //    }
            //}
        }

        protected override GridColumnCollection CreateColumnCollection()
        {
            return new RestoBandedGridColumnCollection(this);
        }

        private static void SetCurrencyNameInternal(GridBandCollection bandCollection, string findPattern, string currencyName)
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
    }

    public class RestoBandedGridViewRegistrator : GridInfoRegistrator
    {        
        public override string ViewName { get { return "RestoBandedGridView"; } }
        public override BaseView CreateView(GridControl grid)
        {
            return new RestoBandedGridView {GridControl = grid};
        }
    }
}
