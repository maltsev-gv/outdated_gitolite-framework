using System;
using System.Collections.Generic;
using System.Text;
using DevExpress.XtraGrid.Views.BandedGrid;
using System.ComponentModel;
using DevExpress.XtraGrid.Columns;

namespace Resto.Framework.UI.Common
{
    public class RestoBandedGridColumn : BandedGridColumn, IRestoGridClipboardColumn
    {
        private bool allowCopy = true;
        private bool allowPaste = true;
        private bool selectAllOnEnter = true;

        [Category("Resto properties")]
        public string BoundedDataId { get; set; }

        [DefaultValue(true)]
        [Category("Resto properties")]
        public bool AllowCopy
        {
            get
            {
                return allowCopy;
            }
            set
            {
                allowCopy = value;
            }
        }

        [DefaultValue(true)]
        [Category("Resto properties")]
        public bool AllowPaste 
        {
            get
            {
                return allowPaste;
            }
            set
            {
                allowPaste = value;
            }
        }

        [Category("Resto properties")]
        public bool SelectAllOnEnter
        {
            get { return selectAllOnEnter; }
            set { selectAllOnEnter = value; }
        }

        public GridColumn Column
        {
            get
            {
                return this;
            }
        }
    }
}
