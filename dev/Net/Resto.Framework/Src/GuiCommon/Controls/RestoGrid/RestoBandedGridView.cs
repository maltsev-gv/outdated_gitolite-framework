using System;
using System.Collections.Generic;
using System.Text;
using DevExpress.XtraGrid.Views.BandedGrid;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Registrator;
using System.ComponentModel;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraGrid.Columns;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.BandedGrid.ViewInfo;
using DevExpress.Data;

namespace Resto.Framework.UI.Common
{
    public class RestoBandedGridView:BandedGridView
    {
        private bool allowCopy = false;
        private bool allowPaste = false;
        private bool allowCut = false;
        private bool supportSorting = false;

        public RestoBandedGridView()
        {
            this.FocusedColumnChanged += new FocusedColumnChangedEventHandler(RestoBandedGridView_FocusedColumnChanged);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(RestoBandedGridView_MouseDown);
        }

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
                GridColumn column = hi.Band.Columns[0];
                ColumnSortOrder newSortOrder = ColumnSortOrder.Ascending;
                if(currentSortOrder == ColumnSortOrder.Ascending)
                {
                    newSortOrder = ColumnSortOrder.Descending;
                }
                else
                {
                    newSortOrder = ColumnSortOrder.Ascending;
                }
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

        protected override GridColumnCollection CreateColumnCollection()
        {
            return new RestoBandedGridColumnCollection(this);
        }

        public void SetCurrencyName(string findPattern,string currencyName)
        {
            SetCurrencyNameInternal(Bands,findPattern,currencyName);
        }

        private void SetCurrencyNameInternal(GridBandCollection bandCollection,string findPattern,string currencyName)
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
            var view = new RestoBandedGridView();
            view.GridControl = grid;
            return view;
        }
    }
}
