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
            //убрано, т.к эта логика ломала работу инвентаризации
            //см баг 6737
            /*
            GridViewInfo info = this.GetViewInfo() as GridViewInfo;
            GridCellInfo cell = info.GetGridCellInfo(this.FocusedRowHandle,
                                                     this.FocusedColumn.AbsoluteIndex);            
            if (cell != null && !cell.ColumnInfo.Column.ReadOnly&&
                (e.PrevFocusedColumn as RestoBandedGridColumn).SelectAllOnEnter)
            {
                this.ActivateEditor(cell);
            }
            */ 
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

        /// <summary>
        /// Устанавливает заголовок и tooltip колонки, с учётом текущей настройки валюты в системе.
        /// </summary>
        /// <param name="fieldName">имя поля, текущей колонки</param>
        /// <param name="mainUnit">имя валюты</param>
        public void SetCurrencyCaption(string fieldName, string mainUnit)
        {
            if (Columns.ColumnByFieldName(fieldName) != null)
            {
                Columns[fieldName].Caption = String.Format(Columns[fieldName].Caption, mainUnit);

                if (!string.IsNullOrEmpty(Columns[fieldName].ToolTip))
                {
                    Columns[fieldName].ToolTip = String.Format(Columns[fieldName].ToolTip, mainUnit);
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
