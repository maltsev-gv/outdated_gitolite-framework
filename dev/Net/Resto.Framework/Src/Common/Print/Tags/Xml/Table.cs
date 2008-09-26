using System.Collections.Generic;
using System.Xml.Linq;
using System.Linq;
using System;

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
            int columnsCount = 0;
            foreach (Column column in columns.Nodes())
                columnsCount++;
            var newColumns = new Column[2*columnsCount-1];
            int columnIndex = 0;
            foreach (Column column in columns.Nodes())
            {
                newColumns[2*columnIndex] = column;
                if (columnIndex<columnsCount-1)
                    newColumns[2*columnIndex+1] = new Column(new WidthAttr("1"));
                columnIndex++;
            }
            int cellsCount = 0;
            foreach (var cell in cells.Nodes())
                cellsCount++;
            var newCells = new Cell[2 * cellsCount - 1];
            int cellIndex = 0;
            foreach (Cell cell in cells.Nodes())
            {
                columnIndex = cellIndex%columnsCount;
                int offset = (cellIndex/columnsCount)*(columnsCount*2 - 1);
                newCells[offset + 2*columnIndex] = cell;
                var isCellLine = cell.FirstNode is Line;
                if (columnIndex < columnsCount - 1)
                {
                    newCells[offset + 2 * columnIndex + 1] = isCellLine ?
                       new Cell(new Line { Symbols = ((Line)cell.FirstNode).Symbols })
                       : new Cell();
                }
                cellIndex++;
            }
            columns.RemoveNodes();
            cells.RemoveNodes();
            columns.Add(newColumns);
            cells.Add(newCells);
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
                int colIndex = cellIndex%columnsCount;
                if(fitToContentColumns[colIndex])
                {
                    var textCell = cell as TextCell;
                    if (textCell!=null && textCell.Value!=null)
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
                if (fitCol!=null)
                {
                    int width = Math.Min(Math.Max(fitToContentColumnsWidth[columnIndex], fitCol.MinWidth),
                                         fitCol.MaxWidth);
                    var widthAttr = fitCol.Attributes().SingleOrDefault(attr => attr is WidthAttr) as WidthAttr;
                    if (widthAttr!=null)
                        widthAttr.Value = width.ToString();
                    else
                        fitCol.Add(new WidthAttr(width.ToString()));
                }
                columnIndex++;
            }
        }
    }
}
