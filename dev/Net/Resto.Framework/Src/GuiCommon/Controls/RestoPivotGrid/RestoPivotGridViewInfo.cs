using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraPivotGrid.Data;
using DevExpress.XtraPivotGrid.ViewInfo;

namespace Resto.Framework.UI.Common
{
    public class RestoPivotGridViewInfo : PivotGridViewInfo
    {
        public RestoPivotGridViewInfo(PivotGridViewInfoData data) : base(data)
        {}

        private void ProcessTabKey(bool shift)
        {
            Point newFocusedCell = VisualItems.FocusedCell;
            // проходим по полям контрола и ставим фокус на следующее поле
            if (shift)
            {
                if (newFocusedCell.X == 0 && newFocusedCell.Y > 0)
                {
                    newFocusedCell.X = CellsArea.ColumnCount - 1;
                    newFocusedCell.Y -= 1;
                }
                else if (newFocusedCell.X > 0)
                {
                    newFocusedCell.X -= 1;
                }
            }
            else
            {
                if (newFocusedCell.X == CellsArea.ColumnCount - 1 && newFocusedCell.Y < CellsArea.RowCount - 1)
                {
                    newFocusedCell.X = 0;
                    newFocusedCell.Y += 1;
                }
                else if (newFocusedCell.X < CellsArea.ColumnCount - 1)
                {
                    newFocusedCell.X += 1;
                }
            }
            VisualItems.StartSelection(true);
            VisualItems.FocusedCell = newFocusedCell;
        }

        public override void KeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
            {
                ProcessTabKey(e.Shift);
            }
            else
            {
                base.KeyDown(e);
            }
        }
    }
}
