using System;
using System.Collections.Generic;
using System.Text;
using DevExpress.XtraGrid.Views.BandedGrid;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Registrator;
using System.ComponentModel;

namespace Resto.Framework.UI.Common
{
    public class RestoBandedGridView:BandedGridView
    {
        private bool allowCopy = false;
        private bool allowPaste = false;
        private bool allowCut = false;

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
