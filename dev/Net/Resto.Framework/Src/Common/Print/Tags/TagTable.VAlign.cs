using System;
using System.Collections.Generic;

using Resto.Framework.Common.Print.VirtualTape.Fonts;

namespace Resto.Framework.Common.Print.Tags
{
    public partial class TagTable {
        private sealed class VAlign
        {
            public static readonly VAlign Top = new VAlign((lines, lineFonts, maxLinesCount, c) =>
            {
                var start = lines.Count;
                for (var i = start; i < maxLinesCount; i++)
                {
                    lines.Add(new string(' ', c.Width));
                    lineFonts[i] = c.InitialFont;
                }
            });

            public static readonly VAlign Center = new VAlign((lines, lineFonts, maxLinesCount, c) => 
            {
                var firstHalf = (maxLinesCount - lines.Count) / 2;

                for (var i = lineFonts.Count - 1; i >= 0; i--)
                {
                    lineFonts[i + firstHalf] = lineFonts[i];
                }

                for (var i = 0; i < firstHalf; i++)
                {
                    lines.Insert(0, new string(' ', c.Width));
                    lineFonts[i] = c.InitialFont;
                }

                for (var i = firstHalf; i < maxLinesCount; i++)
                {
                    lines.Add(new string(' ', c.Width));
                    lineFonts[i] = c.InitialFont;
                }           
            });

            public static readonly VAlign Bottom = new VAlign((lines, lineFonts, maxLinesCount, c) =>
            {
                var count = maxLinesCount - lines.Count;
                for (var i = lineFonts.Count - 1; i >= 0; i--)
                {
                    lineFonts[i + count] = lineFonts[i];
                }

                for (var i = 0; i < count; i++)
                {
                    lines.Insert(0, new string(' ', c.Width));
                    lineFonts[i] = c.InitialFont;
                }
            });

            private Action<List<string>, IDictionary<int, Font>, int, TableColumnTape> FormatAction { get; set; }            
            
            private VAlign(Action<List<string>, IDictionary<int, Font>, int, TableColumnTape> formatAction)
            {
                FormatAction = formatAction;
            }

            public void Format(List<string> lines, IDictionary<int, Font> lineFonts, int maxLinesCount, TableColumnTape column)
            {
                FormatAction(lines, lineFonts, maxLinesCount, column);
            }
        }
    }
}
