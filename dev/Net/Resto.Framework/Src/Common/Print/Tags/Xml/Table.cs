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

        internal void PreProcessInnerVerticlaBorder(Columns columns, Cells cells)
        {
            List<Column> columnNodes = columns.Nodes().OfType<Column>().ToList();
            List<Cell> cellNodes = cells.Nodes().OfType<Cell>().ToList();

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
            columns.RemoveNodes();
            cells.RemoveNodes();
            columns.Add(newColumns);
            cells.Add(newCells);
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

        internal void PreProcessFitToContentColumns(Columns columns, Cells cells)
        {
            int columnIndex = 0;
            var fitToContentColumns = new Dictionary<int, bool>();
            foreach (Column column in columns.Nodes())
            {
                fitToContentColumns.Add(columnIndex, column is FitToContentColumn);
                columnIndex++;
            }
            int columnsCount = columnIndex;
            int cellIndex = 0;
            var fitToContentColumnsWidth = new int[columnsCount];
            foreach (var cell in cells.Nodes())
            {
                int colIndex = cellIndex % columnsCount;
                if (fitToContentColumns[colIndex])
                {
                    var textCell = cell as TextCell;
                    if (textCell != null && textCell.Value != null)
                        fitToContentColumnsWidth[colIndex] = Math.Max(
                            fitToContentColumnsWidth[colIndex],
                            textCell.Value.Length);
                }
                cellIndex++;
            }
            columnIndex = 0;
            foreach (Column column in columns.Nodes())
            {
                var fitCol = column as FitToContentColumn;
                if (fitCol != null)
                {
                    int width = Math.Min(Math.Max(fitToContentColumnsWidth[columnIndex], fitCol.MinWidth),
                                         fitCol.MaxWidth);
                    var widthAttr = fitCol.Attributes().SingleOrDefault(attr => attr is WidthAttr) as WidthAttr;
                    if (widthAttr != null)
                        widthAttr.Value = width.ToString();
                    else
                        fitCol.Add(new WidthAttr(width.ToString()));
                }
                columnIndex++;
            }
        }
    }
}
