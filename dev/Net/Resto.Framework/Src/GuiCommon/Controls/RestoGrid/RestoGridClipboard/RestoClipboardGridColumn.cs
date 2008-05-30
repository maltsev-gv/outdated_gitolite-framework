using System;
using System.Collections.Generic;
using System.Text;
using DevExpress.XtraGrid.Columns;

namespace Resto.Framework.UI.Common
{
    public class RestoClipBoardGridColumn
    {
        public GridColumn Column { get; set; }

        public string BoundedDataId { get; set; }

        public bool AllowCopy { get; set; }

        public bool AllowPaste { get; set; }

        public RestoClipBoardGridColumn(RestoBandedGridColumn column)
        {
            this.Column = column;
            this.AllowCopy = column.AllowCopy;
            this.AllowPaste = column.AllowPaste;
            this.BoundedDataId = column.BoundedDataId;
        }

        public RestoClipBoardGridColumn(RestoGridColumn column)
        {
            this.Column = column;
            this.AllowCopy = column.AllowCopy;
            this.AllowPaste = column.AllowPaste;
            this.BoundedDataId = column.BoundedDataId;
        }

        public RestoClipBoardGridColumn(GridColumn column)
        {
            this.Column = column;
            this.AllowCopy = false;
            this.AllowPaste = false;
            this.BoundedDataId = "";
        }

        public static List<RestoClipBoardGridColumn> CreateColumns(
            GridColumnCollection collection)
        {
            List<RestoClipBoardGridColumn> result = new List<RestoClipBoardGridColumn>();
            foreach (GridColumn column in collection)
                if (column is RestoGridColumn)
                    result.Add(new RestoClipBoardGridColumn(column as RestoGridColumn));
                else if (column is RestoBandedGridColumn)
                    result.Add(new RestoClipBoardGridColumn(column as RestoBandedGridColumn));
                else if (column is GridColumn)
                    result.Add(new RestoClipBoardGridColumn(column));

            return result;
        }

        /*
        public static List<RestoClipBoardGridColumn> CreateColumns(
            RestoBandedGridColumnCollection collection)
        {
            List<RestoClipBoardGridColumn> result = new List<RestoClipBoardGridColumn>();
            foreach (RestoBandedGridColumn column in collection)
                result.Add(new RestoClipBoardGridColumn(column));
            return result;
        }

        public static List<RestoClipBoardGridColumn> CreateColumns(
            RestoGridColumnCollection collection)
        {
            List<RestoClipBoardGridColumn> result = new List<RestoClipBoardGridColumn>();
            foreach (RestoGridColumn column in collection)
                result.Add(new RestoClipBoardGridColumn(column));
            return result;
        }
         */ 
    }
}
