using System.ComponentModel;
using DevExpress.XtraGrid.Views.Grid;

namespace Resto.Framework.UI.Common
{
    [DesignTimeVisible(false), ToolboxItem(false)]
    public class RestoGridView : GridView
    {
        public override void BeginDataUpdate()
        {
            base.BeginDataUpdate();
            var grid = GridControl as RestoGrid;
            if (grid != null)
            {
                grid.BeforeUpdate();
            }
        }

        protected override void EndDataUpdateCore(bool sortOnly)
        {
            base.EndDataUpdateCore(sortOnly);
            if (!sortOnly)
            {
                var grid = GridControl as RestoGrid;
                if (grid != null)
                {
                    grid.AfterUpdate();
                }
            }
        }

        internal new void SetGridControl(DevExpress.XtraGrid.GridControl grid)
        {
            base.SetGridControl(grid);
        }
    }
}