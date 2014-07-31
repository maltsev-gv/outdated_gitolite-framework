using System;

using DevExpress.XtraGrid.Columns;

// ReSharper disable CheckNamespace

namespace Resto.Framework.UI.Common
    // ReSharper restore CheckNamespace
{
    /// <summary>
    /// Аргумент события проверяющего можно ли перейти на следующую ячйку
    /// </summary>
    public class GoToNextCellArgs : EventArgs
    {
        public GoToNextCellArgs(int rowHandle, GridColumn column, bool stop, bool handled)
        {
            RowHandle = rowHandle;
            Column = column;
            Stop = stop;
            Handled = handled;
        }

        public GridColumn Column { get; set; }

        public bool Handled { get; set; }

        public int RowHandle { get; set; }

        public bool Stop { get; set; }
    }
}