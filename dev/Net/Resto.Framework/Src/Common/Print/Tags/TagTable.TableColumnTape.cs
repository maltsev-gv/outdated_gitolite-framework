using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Resto.CashServer.Agent.Print.Alignment;
using Resto.CashServer.Agent.Print.Tags.Xml;
using Resto.CashServer.Agent.Print.TextBlockFormatters;
using Resto.CashServer.Agent.Print.VirtualTape;
using Resto.Framework.Common.Print.VirtualTape;

namespace Resto.CashServer.Agent.Print.Tags
{
    public sealed partial class TagTable
    {
        internal const string ALIGN_ATTRIBUTE = "align";
        internal const string FONT_ATTRIBUTE = "font";
        internal const string FORMATTER_ATTRIBUTE = "formatter";
        internal const string VALIGN_ATTRIBUTE = "valign";
        internal const string WIDTH_ATTRIBUTE = "width";

        private static readonly string VALIGN_TOP = VAlignAttrValue.Top.GetName();
        private static readonly string VALIGN_CENTER = VAlignAttrValue.Center.GetName();
        private static readonly string VALIGN_BOTTOM = VAlignAttrValue.Bottom.GetName();

        private static readonly Dictionary<string, string> ManualAttributes =
            new[] { WIDTH_ATTRIBUTE, AUTOWIDTH_ATTR, MINWIDTH_ATTR, MAXWIDTH_ATTR, CELLSPACING_ATTR }.ToDictionary(i => i);

        private sealed class TableColumnTape : Tape
        {
            private static readonly TableColumnTapeActions Actions;

            private readonly IDictionary<int, TableColumnFont> LineFonts;

            static TableColumnTape()
            {
                Actions = new TableColumnTapeActions
                {
                    {ALIGN_ATTRIBUTE, TagAlign.Center.Name, t => t.SetAlign(AlignCenter.Instance)},              
                    {ALIGN_ATTRIBUTE, TagAlign.Justify.Name, t => t.SetAlign(AlignJustify.Instance)},
                    {ALIGN_ATTRIBUTE, TagAlign.Left.Name, t => t.SetAlign(AlignLeft.Instance)},
                    {ALIGN_ATTRIBUTE, TagAlign.Right.Name, t => t.SetAlign(AlignRight.Instance)},
                    {FONT_ATTRIBUTE, TagFont.F0.Name, t => t.SetFont(t.Fonts.Font0)},
                    {FONT_ATTRIBUTE, TagFont.F1.Name, t => t.SetFont(t.Fonts.Font1)},
                    {FONT_ATTRIBUTE, TagFont.F2.Name, t => t.SetFont(t.Fonts.Font2)},
                    {FORMATTER_ATTRIBUTE, TagFormatter.Cut.Name, t => t.TextBlockFormatter = new CutFormatter()},
                    {FORMATTER_ATTRIBUTE, TagFormatter.Split.Name, t => t.TextBlockFormatter = new SplitFormatter()},
                    {FORMATTER_ATTRIBUTE, TagFormatter.Wrap.Name, t => t.TextBlockFormatter = new WrapFormatter()},
                    {VALIGN_ATTRIBUTE, VALIGN_TOP, t => t.VAlign = VAlign.Top},
                    {VALIGN_ATTRIBUTE, VALIGN_CENTER, t => t.VAlign = VAlign.Center},
                    {VALIGN_ATTRIBUTE, VALIGN_BOTTOM, t => t.VAlign = VAlign.Bottom}
                };
            }

            public TableColumnFont InitialFont { get; private set; }
            private VAlign VAlign { get; set; }
            public int Width { get; set; }
            public WidthType WidthType { get; private set; }

            private TableColumnTape(FontPack fonts, ICharWidthProvider charWidthProvider, string pagecutEsc)
                : base(Copy(fonts), charWidthProvider, pagecutEsc)
            {
                LineFonts = new SortedDictionary<int, TableColumnFont>();
            }

            private static FontPack Copy(FontPack fonts)
            {
                return new FontPack {
                    Font0 = new TableColumnFont(fonts.Font0),
                    Font1 = new TableColumnFont(fonts.Font1),
                    Font2 = new TableColumnFont(fonts.Font2),
                    BarCode = fonts.BarCode
                };
            }

            public void FormatVAlign(List<string> lines, int maxLinesCount)
            {
                var lastFont = LineFonts[LineFonts.Count - 1];
                for (var i = LineFonts.Count; i < lines.Count; i++)
                {
                    LineFonts[i] = lastFont;
                }

                VAlign.Format(lines, LineFonts, maxLinesCount, this);
            }

            public override void SetFont(Font font)
            {
                base.SetFont(font);

                var lastFont = LineFonts[LineFonts.Count - 1];
                for (var i = LineFonts.Count; i < StoredLinesCount; i++)
                {
                    LineFonts[i] = lastFont;
                }
                LineFonts[StoredLinesCount] = (TableColumnFont)font;
            }

            public TableColumnFont GetLineFont(int line)
            {
                return LineFonts[line];
            }

            public static TableColumnTape GetInstance(XmlNode columnNode, ITape tape)
            {
                var ci = new TableColumnTape(tape.Fonts, tape.CharWidthProvider, tape.PagecutEsc);

                InheritValues(ci, tape);
                foreach (var attr in columnNode.Attributes.Cast<XmlAttribute>()
                    .Where(a => !ManualAttributes.ContainsKey(a.Name)))
                {
                    Actions[attr.Name, attr.Value](ci);
                }
                SetWidth(ci, columnNode, tape.CurrentFont.Width);

                return ci;
            }

            public static TableColumnTape GetCopy(TableColumnTape source, ITape tape)
            {
                var copy = new TableColumnTape(source.Fonts, source.CharWidthProvider, tape.PagecutEsc);
                InheritValues(copy, tape);
                return copy;
            }

            private static Font GetFontByTapeCurrentFont(TableColumnTape ci, ITape tape)
            {
                return tape.CurrentFont == tape.Fonts.Font0
                           ? ci.Fonts.Font0
                           : tape.CurrentFont == tape.Fonts.Font1
                                 ? ci.Fonts.Font1
                                 : ci.Fonts.Font2;
            }

            private static void InheritValues(TableColumnTape ci, ITape tape)
            {
                ci.InitialFont = (TableColumnFont)GetFontByTapeCurrentFont(ci, tape);
                ci.LineFonts[0] = ci.InitialFont;

                ci.SetAlign(tape.Align);
                ci.SetFont(ci.InitialFont);
                ci.TextBlockFormatter = tape.TextBlockFormatter;
                ci.VAlign = VAlign.Top;
                ci.Width = 0;
                ci.WidthType = WidthType.Auto;
            }

            private static void SetWidth(TableColumnTape ci, XmlNode node, int totalWidth)
            {
                var widthAttr = node.Attributes[WIDTH_ATTRIBUTE];

                if (widthAttr == null) { return; }

                int width;
                if (int.TryParse(widthAttr.Value, out width))
                {
                    ci.Width = width;
                    ci.WidthType = WidthType.Exactly;
                }
                else if (widthAttr.Value.EndsWith("%") &&
                         int.TryParse(widthAttr.Value.Substring(0, widthAttr.Value.Length - 1), out width))
                {
                    ci.Width = (totalWidth * width) / 100;
                    ci.WidthType = WidthType.Percent;
                }
            }
        }
    }
}
