using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using Resto.CashServer.Agent.Print.VirtualTape;

namespace Resto.CashServer.Agent.Print.Tags
{
    public partial class TagTable : TagBase
    {
        internal const string COLUMNS_TAG = "columns";
        internal const string CELLS_TAG = "cells";
        internal const string COLUMN_TAG = "column";
        internal const string CELL_TAG = "c";
        internal const string TEXTCELL_TAG = "ct";

        internal const string COLSPAN_ATTR = "colspan";
        internal const string CELLSPACING_ATTR = "cellspacing";
        internal const string MINWIDTH_ATTR = "minwidth";
        internal const string MAXWIDTH_ATTR = "maxwidth";
        internal const string AUTOWIDTH_ATTR = "autowidth";

        public static readonly TagTable Instance;

        private TagTable() : base("table") { }

        static TagTable()
        {
            Instance = new TagTable();
        }

        public override void Format(ITape tape, XmlNode node, Dictionary<string, ITag> tags)
        {
            var columns = ((XmlElement)node).GetElementsByTagName(COLUMNS_TAG)[0].ChildNodes.OfType<XmlNode>().ToList();
            var cells = ((XmlElement)node).GetElementsByTagName(CELLS_TAG)[0].ChildNodes.OfType<XmlNode>().ToList();

            if (cells.Count == 0)
                return;

            // Preprocess tags
            PreProcessZeroColSpans(node.OwnerDocument, columns, cells);
            int cellSpacing = GetIntAttr(node, CELLSPACING_ATTR, 1);
            if (cellSpacing != 0)
                PreProcessCellSpacing(node.OwnerDocument, columns, cells, cellSpacing);
            PreProcessAutoWidthColumns(node.OwnerDocument, columns, cells);

            // Prepare formatting
            List<TableColumnTape> columnTapes = GetColumns(columns, tape);
            CalculateAllWidths(columnTapes, tape);
            var rowSpanConfigs = new Dictionary<List<int>, List<TableColumnTape>>(new IntArrayComparer()) {
                { columnTapes.Select(c => 1).ToList(), columnTapes }
            };

            // Format table
            for (var i = 0; i < cells.Count; )
            {
                List<int> currentRowSpanConfig = GetRowSpanConfig(cells, i, columnTapes.Count);
                if (!rowSpanConfigs.ContainsKey(currentRowSpanConfig))
                {
                    rowSpanConfigs.Add(currentRowSpanConfig, CreateColumnsForRowSpanConfig(columnTapes, currentRowSpanConfig, tape));
                }
                var currentColumns = rowSpanConfigs[currentRowSpanConfig];
                int cellsInRow = currentRowSpanConfig.Count;

                for (int j = 0; j < cellsInRow; j++)
                {
                    base.Format(currentColumns[j], cells[i + j], tags);
                }
                FillLines(tape, currentColumns, cellsInRow);
                i += cellsInRow;
            }
        }

        private static int GetIntAttr(XmlNode node, string attrName, int defaultValue)
        {
            return node.Attributes[attrName] != null ? int.Parse(node.Attributes[attrName].Value) : defaultValue;
        }

        private static List<TableColumnTape> CreateColumnsForRowSpanConfig(List<TableColumnTape> columns, List<int> rowSpanConfig, ITape tape)
        {
            var config = new List<TableColumnTape>();
            for (int i = 0, j = 0; i < columns.Count && j < rowSpanConfig.Count; i += rowSpanConfig[j++])
            {
                var sourceColumns = columns.Skip(i).Take(rowSpanConfig[j]).ToList();
                var resultColumn = TableColumnTape.GetCopy(sourceColumns.First(), tape);
                // TODO <ap> Учитывать, что у разных колонок могут быть разные шрифты. (Впрочем, это нигде не используется и всё равно глючит, поэтому полезность под вопросом.)
                resultColumn.Fonts.Font0.Width = sourceColumns.Sum(c => c.Fonts.Font0.Width);
                resultColumn.Fonts.Font1.Width = sourceColumns.Sum(c => c.Fonts.Font1.Width);
                resultColumn.Fonts.Font2.Width = sourceColumns.Sum(c => c.Fonts.Font2.Width);
                resultColumn.Width = sourceColumns.Sum(c => c.Width);
                resultColumn.SetAlign(sourceColumns.First().Align);
                config.Add(resultColumn);
            }
            return config;
        }

        private static List<int> GetRowSpanConfig(IEnumerable<XmlNode> cellsNode, int startIndex, int count)
        {
            int spanSum = 0;
            return cellsNode
                .Skip(startIndex)
                .TakeWhile(node => (spanSum += GetColSpanAttr(node)) <= count)
                .Select(node => GetColSpanAttr(node))
                .ToList();
        }

        private static int GetColSpanAttr(XmlNode node)
        {
            return node.Attributes[COLSPAN_ATTR] != null ? int.Parse(node.Attributes[COLSPAN_ATTR].Value) : 1;
        }

        private static void CalculateAllWidths(List<TableColumnTape> columns, ITape tape)
        {
            int totalWidth = tape.CurrentFont.Width;

            // Случай, когда все колонки уместить по ширине ленты невозможно
            // (например, ширина ленты — 20, количество колонок — 30),
            // обрабатывается выбросом исключения, т.к. пока непонятно, как форматировать такой текст для печати.
            if (totalWidth < columns.Count)
                throw new InvalidOperationException(string.Format("Can't allocate {0} columns in tape with width {1}", columns.Count, totalWidth));


            var columnsWithUndefinedWidth = columns
                .Where(ci => ci.WidthType == WidthType.Auto)
                .ToList();
            var columnsWithDefinedWidth = columns
                .Where(ci => ci.WidthType != WidthType.Auto)
                .ToList();
            int totalDefinedWidth = columnsWithDefinedWidth.Sum(ci => ci.Width);

            if (columnsWithUndefinedWidth.Count > 0)
            {
                int width = (totalWidth - totalDefinedWidth) / columnsWithUndefinedWidth.Count;
                int rest = totalWidth - totalDefinedWidth - columnsWithUndefinedWidth.Count * width;

                for (int i = 0; i < columnsWithUndefinedWidth.Count - rest; i++)
                {
                    columnsWithUndefinedWidth[i].Width = width;
                }

                for (int i = columnsWithUndefinedWidth.Count - rest; i < columnsWithUndefinedWidth.Count; i++)
                {
                    columnsWithUndefinedWidth[i].Width = width + 1;
                }
            }

            // Корректируем ширину колонок на случай, если есть колонки с шириной меньше 1.
            // Это всегда те колонки, ширина которых жёстко не задана (WidthType == WidthType.Auto).
            // Задаём их ширину равной 1, недостающее место отнимаем у колонок с жёстко заданной шириной,
            // пропорционально их ширине.
            // Такая ситуация может воникнуть, если ширина ленты меньше или равна суммарной
            // ширине колонок с жёстко заданной шириной (баг № 7922).
            if (columnsWithUndefinedWidth.Any(c => c.Width < 1))
            {
                int summaryWidthSizeToReduce = 0;
                foreach (var column in columnsWithUndefinedWidth.Where(c => c.Width < 1))
                {
                    summaryWidthSizeToReduce += 1 - column.Width;
                    column.Width = 1;
                }

                ReduceColumnsWidth(columnsWithDefinedWidth, summaryWidthSizeToReduce);
            }


            UpdateFontWidth(columns, tape, fp => fp.Font0);
            UpdateFontWidth(columns, tape, fp => fp.Font1);
            UpdateFontWidth(columns, tape, fp => fp.Font2);
        }

        private static void ReduceColumnsWidth(ICollection<TableColumnTape> columns, int widthSizeToReduce)
        {
            if (widthSizeToReduce < 1)
                throw new ArgumentOutOfRangeException("widthSizeToReduce", widthSizeToReduce, "Width size to reduce should be positive");
            if (columns == null)
                throw new ArgumentNullException("columns");
            if (columns.Count == 0)
                throw new ArgumentException("Columns list is empty", "columns");

            var sortedColumns = columns.OrderByDescending(c => c.Width).ToArray();
            var valuesToReduce = AllocateValueInProportion(widthSizeToReduce, sortedColumns.Select(c => c.Width).ToArray());

            for (int i = 0; i < sortedColumns.Length; i++)
            {
                sortedColumns[i].Width -= valuesToReduce[i];
            }
        }

        private static int[] AllocateValueInProportion(int value, ICollection<int> weights)
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException("value", value, "Value should be non-negative");
            if (weights == null)
                throw new ArgumentNullException("weights");
            if (weights.Count == 0)
                throw new ArgumentException("Weights list is empty", "weights");

            var weightsSum = weights.Sum();

            var valueForUnitOfWeight = (double)value / weightsSum;
            var allocation = weights.Select(w => (int)(w * valueForUnitOfWeight)).ToArray();

            // Остаток от деления распределяем по еденице, с начала списка распределённых значений
            for (int i = 0; i < value - allocation.Sum(); i++)
            {
                ++allocation[i];
            }

            return allocation;
        }

        private static void FillLines(ITape tape, List<TableColumnTape> columns, int columnsCount)
        {
            List<List<string>> lineBlocks = columns.Select(c => c.GetLines()).ToList();
            int maxLinesCount = lineBlocks.Max(l => l.Count);

            for (int i = 0; i < columns.Count; i++)
            {
                columns[i].FormatVAlign(lineBlocks[i], maxLinesCount);
            }

            AppendLines(columns, lineBlocks, tape, maxLinesCount, columnsCount);
            columns.ForEach(c => c.Clean());
        }

        private static void AppendLines(IList<TableColumnTape> columns, IList<List<string>> lineBlocks,
            ITape tape, int maxLinesCount, int columnsCount)
        {
            var sb = new StringBuilder();
            var currentFontEsc = tape.CurrentFont.Esc;

            for (int i = 0; i < maxLinesCount; i++)
            {
                for (int j = 0; j < columnsCount; j++)
                {
                    var esc = columns[j].GetLineFont(i).ParentEsc;
                    currentFontEsc = AppendText(currentFontEsc, esc, sb, lineBlocks[j][i]);
                }
                for (int j = columnsCount; j < columns.Count; j++)
                {
                    sb.Append(new string(' ', columns[j].Width));
                }
                tape.AppendLineWithoutFormatting(sb.ToString());
                sb.Remove(0, sb.Length);
            }
        }

        private static string AppendText(string currentFontEsc, string esc, StringBuilder sb, string s)
        {
            if (currentFontEsc != esc)
            {
                currentFontEsc = esc;
                sb.Append(esc);
            }
            sb.Append(s);
            return currentFontEsc;
        }

        private static List<TableColumnTape> GetColumns(IEnumerable<XmlNode> columns, ITape tape)
        {
            return columns.Select(columnNode => TableColumnTape.GetInstance(columnNode, tape)).ToList();
        }

        private static void UpdateFontWidth(List<TableColumnTape> columns,
            ITape tape, Func<FontPack, Font> fontSelector)
        {
            int totalFontWidth = fontSelector(tape.Fonts).Width;
            int totalWidth = tape.CurrentFont.Width;

            columns.ForEach(c => fontSelector(c.Fonts).Width = (c.Width * totalFontWidth) / totalWidth);

            int rest = totalFontWidth - columns.Sum(c => fontSelector(c.Fonts).Width);
            for (int i = columns.Count - rest; i < columns.Count; i++)
            {
                fontSelector(columns[i].Fonts).Width++;
            }
        }
    }
}
