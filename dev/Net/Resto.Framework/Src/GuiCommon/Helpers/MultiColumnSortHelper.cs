using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.Utils.Drawing;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using Resto.Framework.Common;

namespace Resto.Framework.UI.Common
{
    public class MultiColumnSortHelper
    {
        private readonly GridView gridView;
        private int currentSortColumn = -1;
        private readonly Dictionary<GridColumn, GridColumnSortInfo> mapColumn2SortInfo = new Dictionary<GridColumn, GridColumnSortInfo>();
        private readonly bool initialSortAllowed;

        public MultiColumnSortHelper(GridControl gridControl)
        {
            if (!(gridControl.MainView is GridView))
                throw new RestoException("MultiColumnSortHelper cannot be used with non GridView views.");
            gridView = (GridView)gridControl.MainView;
            gridView.CustomDrawColumnHeader += gridView_CustomDrawColumnHeader;
            gridView.MouseDown += gridView_MouseDown;
            gridView.MouseUp += gridView_MouseUp;
            gridView.EndSorting += gridView_EndSorting;
            gridView.StartSorting += gridView_StartSorting;
            gridView.ColumnWidthChanged += gridView_ColumnWidthChanged;
            gridView.BeforeLoadLayout += gridView_BeforeLoadLayout;
            initialSortAllowed = gridView.OptionsCustomization.AllowSort.Equals(DefaultBoolean.True);
        }

        void gridView_CustomDrawColumnHeader(object sender, ColumnHeaderCustomDrawEventArgs e)
        {
            if (e.Info.Type == GridColumnInfoType.Column && e.Column != null && e.Column.GroupIndex == -1)
            {
                foreach (DrawElementInfo item in e.Info.InnerElements)
                {
                    if (item.ElementPainter is SortedShapeObjectPainter && e.Column.AbsoluteIndex != currentSortColumn)
                        item.ElementInfo.Bounds = Rectangle.Empty;
                }
                e.Painter.DrawObject(e.Info);
                e.Handled = true;
            }
            else
                e.Handled = false;
        }

        public void SortByColumn(string boundFieldName)
        {
            SortByColumn(boundFieldName, ColumnSortOrder.Ascending);
        }

        public void SortByColumn(string boundFieldName, ColumnSortOrder sortOrder)
        {
            GridColumn column = gridView.Columns[boundFieldName];
            if (column == null)
                throw new RestoException("MultiColumnSortHelper.SortByColumn(), column '" + boundFieldName + "' was not found.");
            SortByColumn(column, sortOrder);
        }

        public void SortByColumn(int absoluteIndex)
        {
            SortByColumn(absoluteIndex, ColumnSortOrder.Ascending);
        }

        public void SortByColumn(int absoluteIndex, ColumnSortOrder SortOrder)
        {
            if (absoluteIndex < 0 || absoluteIndex >= gridView.Columns.Count)
                throw new RestoException("MultiColumnSortHelper.SortByColumn(), invalid absolute index: " + absoluteIndex);
            SortByColumn(gridView.Columns[absoluteIndex]);
        }

        public void SortByColumn(GridColumn column)
        {
            SortByColumn(column, ColumnSortOrder.Ascending);
        }

        public void SortByColumn(GridColumn column, ColumnSortOrder sortOrder)
        {
            if (column.GroupIndex != -1)
            {
                column.SortOrder = sortOrder;
            }
            else
            {
                gridView.SortInfo.BeginUpdate();
                try
                {
                    int groups = gridView.SortInfo.GroupCount;
                    gridView.SortInfo.Remove(column);
                    if (mapColumn2SortInfo.ContainsKey(column))
                    {
                        mapColumn2SortInfo[column].SortOrder = sortOrder;
                        gridView.SortInfo.Insert(groups, mapColumn2SortInfo[column]);
                    }
                    else
                    {
                        GridColumnSortInfo sortInfo = new GridColumnSortInfo(column, sortOrder);
                        gridView.SortInfo.Insert(groups, sortInfo);
                        mapColumn2SortInfo.Add(column, sortInfo);
                    }
                    gridView.SortInfo.GroupCount = groups;
                }
                finally
                {
                    gridView.SortInfo.EndUpdate();
                    currentSortColumn = column.AbsoluteIndex;
                }
            }
        }

        public void ClearSorting()
        {
            gridView.SortInfo.ClearSorting();
            mapColumn2SortInfo.Clear();
        }

        void GridViewClick(EventArgs ea)
        {
            if (!(ea is MouseEventArgs))
                return;
            MouseEventArgs e = (MouseEventArgs)ea;
            if (e.Button != MouseButtons.Left)
                return;
            GridHitInfo gridHitInfo = gridView.CalcHitInfo(e.Location);
            if (gridHitInfo != null && gridHitInfo.IsValid &&
                gridHitInfo.InColumnPanel && gridHitInfo.Column != null &&
                gridHitInfo.HitTest == GridHitTest.Column)
            {
                if (gridHitInfo.Column.OptionsColumn.AllowSort == DefaultBoolean.True ||
                    (gridHitInfo.Column.OptionsColumn.AllowSort == DefaultBoolean.Default && initialSortAllowed))
                {
                    //switch (gridHitInfo.Column.SortOrder)
                    if (!mapColumn2SortInfo.ContainsKey(gridHitInfo.Column))
                    {
                        GridColumnSortInfo sortInfo = new GridColumnSortInfo(gridHitInfo.Column, ColumnSortOrder.None);
                        mapColumn2SortInfo.Add(gridHitInfo.Column, sortInfo);
                    }
                    switch (mapColumn2SortInfo[gridHitInfo.Column].SortOrder)
                    {
                        case ColumnSortOrder.None:
                        case ColumnSortOrder.Descending:
                        default:
                            SortByColumn(gridHitInfo.Column, ColumnSortOrder.Ascending);
                            break;
                        case ColumnSortOrder.Ascending:
                            SortByColumn(gridHitInfo.Column, ColumnSortOrder.Descending);
                            break;
                    }
                }
            }
        }

        bool cancelMouseUp = false;

        void gridView_ColumnWidthChanged(object sender, ColumnEventArgs e)
        {
            cancelMouseUp = false;
        }

        void gridView_MouseUp(object sender, MouseEventArgs e)
        {
            if (!cancelMouseUp)
                GridViewClick(e);
        }

        void gridView_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;
            GridHitInfo gridHitInfo = gridView.CalcHitInfo(e.Location);
            if (gridHitInfo != null && gridHitInfo.IsValid &&
                gridHitInfo.InColumnPanel && gridHitInfo.HitTest == GridHitTest.ColumnEdge)
            {
                cancelMouseUp = true;
            }
        }

        void gridView_StartSorting(object sender, EventArgs e)
        {
            if (!loadingLayout)
                gridView.OptionsCustomization.AllowSort = false;
        }

        void gridView_EndSorting(object sender, EventArgs e)
        {
            if (loadingLayout)
            {
                int groups = gridView.SortInfo.GroupCount;
                if (gridView.SortInfo.Count > groups)
                {
                    currentSortColumn = gridView.SortInfo[groups].Column.AbsoluteIndex;
                    for (int i = groups; i < gridView.SortInfo.Count; i++)
                        mapColumn2SortInfo[gridView.SortInfo[i].Column] = gridView.SortInfo[i];
                }
            }
            else
                gridView.OptionsCustomization.AllowSort = true;
        }

        bool loadingLayout = false;

        void gridView_BeforeLoadLayout(object sender, LayoutAllowEventArgs e)
        {
            loadingLayout = true;
        }

        public void LayoutRestored()
        {
            loadingLayout = false;
        }
    }
}
