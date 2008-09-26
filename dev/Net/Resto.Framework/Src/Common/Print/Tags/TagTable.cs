using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Resto.CashServer.Agent.Print.VirtualTape;
using System.Text;

namespace Resto.CashServer.Agent.Print.Tags {
    public partial class TagTable : TagBase
    {
        internal const string COLUMNS_TAG = "columns";
        internal const string CELLS_TAG = "cells";
        internal const string COLUMN_TAG = "column";
        internal const string CELL_TAG = "c";

        public static readonly TagTable Instance;

        private TagTable() : base("table") { }

        static TagTable()
        {
            Instance = new TagTable();
        }

        public override void Format(ITape tape, XmlNode node, Dictionary<string, ITag> tags) 
        {
            var columnsNode = (XmlElement)((XmlElement)node).GetElementsByTagName(COLUMNS_TAG)[0];
            var cellsNode = (XmlElement)((XmlElement)node).GetElementsByTagName(CELLS_TAG)[0];

            if (!cellsNode.HasChildNodes) { return; }

            var columns = GetColumns(columnsNode, tape);
            CalculateAllWidth(columns, tape);

            for (var i = 0; i < cellsNode.ChildNodes.Count; i += columns.Count)
            {
                var cellsInRow = Math.Min(columns.Count, cellsNode.ChildNodes.Count - i);
                for (var j = 0; j < cellsInRow; j++)
                {
                    base.Format(columns[j], cellsNode.ChildNodes[i + j], tags);
                }
                FillLines(tape, columns, cellsInRow);
            }
        }

        private static void CalculateAllWidth(List<TableColumnTape> columns, ITape tape)
        {
            int totalWidth = tape.CurrentFont.Width;

            var columnsWithUndefinedWidth = columns
                .Where(ci => ci.WidthType == WidthType.Auto)
                .ToList();
            var totalDefinedWidth = columns
                .Where(ci => ci.WidthType != WidthType.Auto)
                .Sum(ci => ci.Width);

            if (columnsWithUndefinedWidth.Count > 0)
            {
                var width = (totalWidth - totalDefinedWidth)/columnsWithUndefinedWidth.Count;
                var rest = totalWidth - totalDefinedWidth - columnsWithUndefinedWidth.Count*width;

                for (var i = 0; i < columnsWithUndefinedWidth.Count - rest; i++)
                {
                    columnsWithUndefinedWidth[i].Width = width;
                }

                for (var i = columnsWithUndefinedWidth.Count - rest; i < columnsWithUndefinedWidth.Count; i++)
                {
                    columnsWithUndefinedWidth[i].Width = width + 1;
                }
            }

            UpdateFontWidth(columns, tape, fp => fp.Font0);
            UpdateFontWidth(columns, tape, fp => fp.Font1);
            UpdateFontWidth(columns, tape, fp => fp.Font2);
        }

        private static void FillLines(ITape tape, List<TableColumnTape> columns, int columnsCount)
        {
            var lineBlocks = columns.Select(c => c.GetLines()).ToList();
            var maxLinesCount = lineBlocks.Max(l => l.Count);

            for (var i = 0; i < columns.Count; i++) 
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
            
            for (var i = 0; i < maxLinesCount; i++) 
            {
                for (var j = 0; j < columnsCount; j++)
                {
                    var esc = columns[j].GetLineFont(i).ParentEsc;
                    currentFontEsc = AppendText(currentFontEsc, esc, sb, lineBlocks[j][i]);
                }
                for (var j = columnsCount; j < columns.Count; j++)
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

        private static List<TableColumnTape> GetColumns(XmlNode columnsNode, ITape tape) 
        {
            var columns = new List<TableColumnTape>();
            foreach (XmlNode columnNode in columnsNode.ChildNodes) 
            {
                columns.Add(TableColumnTape.GetInstance(columnNode, tape));
            }
            return columns;
        }

        private static void UpdateFontWidth(List<TableColumnTape> columns,
            ITape tape, Func<FontPack, Font> fontSelector)
        {
            int totalFontWidth = fontSelector(tape.Fonts).Width;
            int totalWidth = tape.CurrentFont.Width;

            columns.ForEach(c => 
                fontSelector(c.Fonts).Width = (c.Width*totalFontWidth)/totalWidth);

            int rest = totalFontWidth - columns.Sum(c => fontSelector(c.Fonts).Width);
            for (var i = columns.Count - rest; i < columns.Count; i++) {
                fontSelector(columns[i].Fonts).Width++;
            }
        }
    }
}
