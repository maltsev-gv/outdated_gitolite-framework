using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Resto.Framework.Common;

namespace Resto.CashServer.Agent.Print.Tags
{
    public partial class TagTable
    {
        private static void PreProcessZeroColSpans(XmlDocument doc, List<XmlNode> columns, List<XmlNode> cells)
        {
            // TODO <ap> Подсчитывать количество незанятых ячеек до конца строки
            foreach (XmlNode cell in cells.Where(cell => GetIntAttr(cell, COLSPAN_ATTR, 1) == 0))
                cell.Attributes[COLSPAN_ATTR].Value = columns.Count.ToString();
        }

        private static void PreProcessCellSpacing(XmlDocument doc, List<XmlNode> columns, List<XmlNode> cells, int cellSpacing)
        {
            int columnsCount = columns.Count;
            columns.Set(columns.SelectWithSeparator(n => n,
                (prev, next) =>
                {
                    var spaceColumn = doc.CreateElement(COLUMN_TAG);
                    var widthAttr = spaceColumn.Attributes.Append(doc.CreateAttribute(WIDTH_ATTRIBUTE));
                    widthAttr.Value = cellSpacing.ToString();
                    return spaceColumn;
                }).ToList());

            var newCells = new List<XmlNode>();
            for (int i = 0; i < cells.Count; )
            {
                int spanSum = 0;
                int lineLength = cells.Skip(i).TakeWhile(c => (spanSum += GetIntAttr(c, COLSPAN_ATTR, 1)) <= columnsCount).Count();
                if (lineLength == 0)
                    throw new InvalidOperationException("Incorrect row spans.");
                newCells.AddRange(cells.Skip(i).Take(lineLength).SelectWithSeparator(ExpandCellSpan, (prev, next) => CopyEmptyCell(doc, prev)));
                i += lineLength;
            }
            cells.Set(newCells);
        }

        private static XmlNode ExpandCellSpan(XmlNode cell)
        {
            var colSpanAttr = cell.Attributes[COLSPAN_ATTR];
            if (colSpanAttr != null)
                colSpanAttr.Value = (int.Parse(colSpanAttr.Value) * 2 - 1).ToString();
            return cell;
        }

        private static XmlNode CopyEmptyCell(XmlDocument doc, XmlNode cellPrev)
        {
            var cellNode = doc.CreateElement(CELL_TAG);
            if (cellPrev.FirstChild != null && cellPrev.FirstChild.Name == TagFill.Fill.Name)
            {
                // <c><fill symbols=""><np/></fill></c>
                XmlNode lineNode = cellNode.AppendChild(doc.CreateElement(TagFill.Fill.Name));
                lineNode.AppendChild(doc.CreateElement(TagNp.Instance.Name));
                XmlAttribute symbolsAttr = lineNode.Attributes.Append(doc.CreateAttribute(TagFill.SYMBOLS_ATTRIBUTE));
                symbolsAttr.Value = cellPrev.FirstChild.Attributes[TagFill.SYMBOLS_ATTRIBUTE].Value;
            }
            return cellNode;
        }

        private static void PreProcessAutoWidthColumns(XmlDocument doc, List<XmlNode> columns, IEnumerable<XmlNode> cells)
        {
            var columnInfos = columns
                .Select(column => new AutoWidthColumnInfo {
                    Node = column.Attributes[AUTOWIDTH_ATTR] != null ? column : null,
                    MaxCellWidth = 0,
                })
                .ToList();

            int span = 0;
            foreach (var cell in cells)
            {
                AutoWidthColumnInfo columnInfo = columnInfos[span];
                if (columnInfo.Node != null && cell.Name == TEXTCELL_TAG && cell.InnerText != null)
                    columnInfo.MaxCellWidth = Math.Max(columnInfo.MaxCellWidth, cell.InnerText.Length);
                span += GetIntAttr(cell, COLSPAN_ATTR, 1);
                if (span >= columns.Count)
                    span = 0;
            }

            foreach (var column in columnInfos.Where(c => c.Node != null))
            {
                string widthValue = Math.Min(
                    Math.Max(
                        column.MaxCellWidth,
                        GetIntAttr(column.Node, MINWIDTH_ATTR, 1)),
                    GetIntAttr(column.Node, MAXWIDTH_ATTR, int.MaxValue))
                    .ToString();
                var widthAttr = column.Node.Attributes[WIDTH_ATTRIBUTE] ?? column.Node.Attributes.Append(doc.CreateAttribute(WIDTH_ATTRIBUTE));
                widthAttr.Value = widthValue;
            }
        }

        private class AutoWidthColumnInfo
        {
            public XmlNode Node { get; set; }
            public int MaxCellWidth { get; set; }
        }
    }
}
