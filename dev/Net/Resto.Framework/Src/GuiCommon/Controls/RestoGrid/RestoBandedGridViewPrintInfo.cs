using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraGrid.Views.Printing;
using DevExpress.XtraPrinting;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Наследник BandedGridViewPrintInfo, обеспечивающий дополнительную обработку ячеек при экспорте в Excel.
    /// </summary>
    /// <remarks>Весь смысловой код содержится в классе <see cref="RestoGridExportFormatter"/>;
    /// данный класс просто является обёрткой над ним</remarks>
    internal class RestoBandedGridViewPrintInfo : BandedGridViewPrintInfo, IGridViewPrintInfo
    {
        private readonly RestoGridExportFormatter formatter;

        public RestoBandedGridViewPrintInfo(PrintInfoArgs args)
            : base(args)
        {
            formatter = new RestoGridExportFormatter(this);
        }

        protected override void PrintRowCell(int rowHandle, GridCellInfo cell, Rectangle r)
        {
            formatter.PrintRowCell(rowHandle, cell, r);
        }

        public override void PrintFooterPanel(IBrickGraphics graph)
        {
            formatter.PrintFooterPanel(graph);
        }

        protected override void PrintRowFooterCore(int prevRowHandle, int level, int fcount)
        {
            formatter.PrintRowFooterCore(prevRowHandle, level, fcount);
        }

        #region IGridViewPrintInfo implementation

        GridView IGridViewPrintInfo.View
        {
            get { return View; }
        }

        IEnumerable<PrintColumnInfo> IGridViewPrintInfo.Columns
        {
            get { return Columns; }
        }

        int IGridViewPrintInfo.RowLineCount
        {
            get { return RowLineCount; }
        }

        int IGridViewPrintInfo.Y
        {
            get { return Y; }
            set { Y = value; }
        }

        int IGridViewPrintInfo.Indent
        {
            get { return Indent; }
        }

        int IGridViewPrintInfo.MaxRowWidth
        {
            get { return fMaxRowWidth; }
        }

        BrickCache IGridViewPrintInfo.Bricks
        {
            get { return Bricks; }
        }

        bool IGridViewPrintInfo.UsePanelBrickDisableDrawing
        {
            get { return UsePanelBrickDisableDrawing; }
            set { UsePanelBrickDisableDrawing = value; }
        }

        IBrickGraphics IGridViewPrintInfo.Graph
        {
            get { return Graph; }
        }

        GridViewInfo IGridViewPrintInfo.ViewViewInfo
        {
            get { return ViewViewInfo; }
        }

        int IGridViewPrintInfo.GetGroupFooterHeight()
        {
            var fieldInfo = typeof(BandedGridViewPrintInfo).GetField("groupFooterHeight", BindingFlags.Instance | BindingFlags.NonPublic);
            return fieldInfo == null ? 0 : Convert.ToInt32(fieldInfo.GetValue(this));
        }

        int IGridViewPrintInfo.GetFooterPanelHeight()
        {
            var fieldInfo = typeof(BandedGridViewPrintInfo).GetField("footerPanelHeight", BindingFlags.Instance | BindingFlags.NonPublic);
            return fieldInfo == null ? 0 : Convert.ToInt32(fieldInfo.GetValue(this));
        }

        void IGridViewPrintInfo.SetDefaultBrickStyle(IBrickGraphics graph, BrickStyle style)
        {
            SetDefaultBrickStyle(graph, style);
        }

        IVisualBrick IGridViewPrintInfo.DrawBrick(IBrickGraphics graph, string typeName, RectangleF rect)
        {
            return DrawBrick(graph, typeName, rect);
        }

        ITextBrick IGridViewPrintInfo.DrawTextBrick(IBrickGraphics graph, string text, RectangleF rect)
        {
            return DrawTextBrick(graph, text, rect);
        }

        void IGridViewPrintInfo.BasePrintRowCell(int rowHandle, GridCellInfo cell, Rectangle r)
        {
            base.PrintRowCell(rowHandle, cell, r);
        }

        #endregion
    }
}
