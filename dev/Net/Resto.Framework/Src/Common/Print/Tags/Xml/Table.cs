using System.Collections.Generic;
using System.Xml.Linq;
using System.Linq;
using System;
using Resto.Framework.Common;

namespace Resto.CashServer.Agent.Print.Tags.Xml
{
    public class Table : XElement
    {
        private readonly bool needInnerVerticalBorder;

        public Table(Columns collumns, Cells cells)
            : base(TagTable.Instance.Name, collumns, cells)
        {
            preProcessTable(collumns, cells);
        }

        public Table(Columns collumns, Cells cells, bool needInnerVerticalBorder)
            : base(TagTable.Instance.Name, collumns, cells)
        {
            this.needInnerVerticalBorder = needInnerVerticalBorder;
            preProcessTable(collumns, cells);
        }

        private void preProcessTable(Columns collumns, Cells cells)
        {
            if (needInnerVerticalBorder)
                PreProcessInnerVerticlaBorder(collumns, cells);
            PreProcessFitToContentColumns(collumns, cells);
        }

        internal void PreProcessInnerVerticlaBorder(Columns columnsNode, Cells cellsNode)
        {
            List<Column> columnNodes = columnsNode.Nodes().OfType<Column>().ToList();
            List<Cell> cellNodes = cellsNode.Nodes().OfType<Cell>().ToList();

            var newColumns = columnNodes.SelectWithSeparator(n => n,
                (n1, n2) => new Column(new WidthAttr("1")));
            var newCells = new List<Cell>();
            for (int i = 0; i < cellNodes.Count; )
            {
                int lineLength = GetLineLength(cellNodes, i, columnNodes.Count);
                if (lineLength == 0)
                    throw new InvalidOperationException("Incorrect row spans.");
                newCells.AddRange(cellNodes.Skip(i).Take(lineLength).SelectWithSeparator<Cell, Cell>(ExpandCellSpan, CopyEmptyCell));
                i += lineLength;
            }
            columnsNode.ReplaceNodes(newColumns);
            cellsNode.ReplaceNodes(newCells);
        }

        private static int GetLineLength(List<Cell> cells, int startIndex, int columnsCount)
        {
            int spanSum = 0;
            return cells.Skip(startIndex).TakeWhile(c => (spanSum += GetCellSpan(c)) <= columnsCount).Count();
        }

        private static int GetCellSpan(Cell cell)
        {
            var colSpanAttr = cell.Attribute(TagTable.COLSPAN_ATTRIBUTE);
            return colSpanAttr != null ? int.Parse(colSpanAttr.Value) : 1;
        }

        private static Cell ExpandCellSpan(Cell cell)
        {
            var colSpanAttr = cell.Attribute(TagTable.COLSPAN_ATTRIBUTE);
            if (colSpanAttr != null)
                colSpanAttr.Value = (int.Parse(colSpanAttr.Value) * 2 - 1).ToString();
            return cell;
        }

        private static Cell CopyEmptyCell(Cell cellPrev, Cell cellNext)
        {
            return cellPrev.FirstNode is Line
                ? new Cell(new Line { Symbols = ((Line)cellPrev.FirstNode).Symbols })
                : new Cell();
        }

        internal void PreProcessFitToContentColumns(Columns columnsNode, Cells cellsNode)
        {
            List<Column> columnNodes = columnsNode.Nodes().OfType<Column>().ToList();
            List<Cell> cellNodes = cellsNode.Nodes().OfType<Cell>().ToList();

            var columnInfos = columnNodes
                .Select(column => new FitColumnInfo
                {
                    Node = column as FitToContentColumn,
                    MaxCellWidth = 0,
                })
                .ToList();

            int span = 0;
            foreach (var cell in cellNodes)
            {
                var columnInfo = columnInfos[span];
                if (columnInfo.Node != null && cell is TextCell && cell.Value != null)
                    columnInfo.MaxCellWidth = Math.Max(columnInfo.MaxCellWidth, cell.Value.Length);
                span += GetCellSpan(cell);
                if (span >= columnNodes.Count)
                    span = 0;
            }

            foreach (var column in columnInfos.Where(c => c.Node != null))
            {
                string widthValue = Math.Min(Math.Max(column.MaxCellWidth, column.Node.MinWidth), column.Node.MaxWidth).ToString();
                var widthAttr = column.Node.Attribute(TagTable.WIDTH_ATTRIBUTE);
                if (widthAttr != null)
                    widthAttr.Value = widthValue;
                else
                    column.Node.Add(new WidthAttr(widthValue));
            }
        }

        private class FitColumnInfo
        {
            public FitToContentColumn Node { get; set; }
            public int MaxCellWidth { get; set; }
        }
    }
}
