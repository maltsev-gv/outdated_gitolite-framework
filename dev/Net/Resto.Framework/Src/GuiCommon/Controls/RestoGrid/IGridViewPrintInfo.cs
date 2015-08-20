using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraGrid.Views.Printing;
using DevExpress.XtraPrinting;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Интерфейс, выставляющий необходимые для работы <see cref="RestoGridExportFormatter"/>
    /// свойства и методы классов <see cref="RestoGridViewPrintInfo"/> и <see cref="RestoBandedGridViewPrintInfo"/>
    /// </summary>
    internal interface IGridViewPrintInfo
    {
        GridView View { get; }
        IEnumerable<PrintColumnInfo> Columns { get; }
        int RowLineCount { get; }
        int Y { get; set; }
        int Indent { get; }
        int MaxRowWidth { get; }
        BrickCache Bricks { get; }
        bool UsePanelBrickDisableDrawing { get; set; }
        IBrickGraphics Graph { get; }
        GridViewInfo ViewViewInfo { get; }

        int GetGroupFooterHeight();
        int GetFooterPanelHeight();
        void SetDefaultBrickStyle(IBrickGraphics graph, BrickStyle style);
        IVisualBrick DrawBrick(IBrickGraphics graph, string typeName, RectangleF rect);
        ITextBrick DrawTextBrick(IBrickGraphics graph, string text, RectangleF rect);
        void BasePrintRowCell(int rowHandle, GridCellInfo cell, Rectangle r);
    }
}
