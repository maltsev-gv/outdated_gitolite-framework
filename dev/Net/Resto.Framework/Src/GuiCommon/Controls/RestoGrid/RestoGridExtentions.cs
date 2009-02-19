using DevExpress.XtraGrid.Views.Grid;
using System.Collections.Generic;
namespace Resto.Framework.UI.Common
{
    public static class RestoGridExtentions
    {
        public static int GetGroupRowsCount(this GridView gridView)
        {
            if(gridView == null)
            {
                return 0;
            }
            int ind = -1;
            int count = 0;
            while(gridView.IsValidRowHandle(ind))
            {
                ind--;
                count++;
            }
            return count;
        }

        public static void SelectRowsWithExpand(this GridView gridView, List<int> rowsToSelect)
        {
            foreach (int ind in rowsToSelect)
            {
                int parentHandle = gridView.GetParentRowHandle(ind);
                if (gridView.IsValidRowHandle(parentHandle) && gridView.IsGroupRow(parentHandle))
                {
                    gridView.ExpandGroupRowFromDownToUp(parentHandle);
                }
                gridView.SelectRow(ind);
            }
        }

        public static void ExpandGroupRowFromDownToUp(this GridView gridView, int groupRowHandle)
        {
            if (gridView == null)
            {
                return;
            }
            if (!gridView.IsValidRowHandle(groupRowHandle) || !gridView.IsGroupRow(groupRowHandle))
            {
                return;
            }
            int parentRowHandle = gridView.GetParentRowHandle(groupRowHandle);
            gridView.ExpandGroupRow(groupRowHandle);
            if (gridView.IsValidRowHandle(parentRowHandle) && gridView.IsGroupRow(parentRowHandle))
            {
                gridView.ExpandGroupRowFromDownToUp(parentRowHandle);
            }
        }
    }
}