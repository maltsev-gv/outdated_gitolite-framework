using System;
using System.Collections.Generic;
using System.Text;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;

namespace Resto.Framework.UI.Common
{
    public class RestoGridColumnCollection:GridColumnCollection
    {
        public RestoGridColumnCollection(ColumnView view)
            : base(view)
        {
        }

        protected override GridColumn CreateColumn()
        {
            return new RestoGridColumn();
        }
    }
}
