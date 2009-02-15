using System;
using System.Collections.Generic;
using System.Text;
using DevExpress.XtraGrid.Views.BandedGrid;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Registrator;
using System.ComponentModel;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

namespace Resto.Framework.UI.Common
{
    public class RestoBandedGridView:BandedGridView
    {
        private bool allowCopy = false;
        private bool allowPaste = false;
        private bool allowCut = false;

        public RestoBandedGridView()
        {
            this.FocusedColumnChanged += new FocusedColumnChangedEventHandler(RestoBandedGridView_FocusedColumnChanged);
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

        protected override DevExpress.XtraGrid.Columns.GridColumnCollection CreateColumnCollection()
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
