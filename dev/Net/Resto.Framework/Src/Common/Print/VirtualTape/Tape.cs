using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Xsl;
using JetBrains.Annotations;
using Resto.CashServer.Agent.Print.Alignment;
using Resto.CashServer.Agent.Print.Tags;
using Resto.CashServer.Agent.Print.TextBlockFormatters;
using Resto.Framework.Common.Print.VirtualTape;
using Resto.Framework.Properties;

namespace Resto.CashServer.Agent.Print.VirtualTape
{
    public partial class Tape : ITape, ITextBlock
    {
        private static readonly Lazy<XslCompiledTransform> docPreProcess = new Lazy<XslCompiledTransform>(
            () =>
            {
                var temp = new XslCompiledTransform();
                temp.Load(XmlReader.Create(new StringReader(Resources.DocPreProcess)));
                return temp;
            });

        private static XslCompiledTransform DocPreProcess
        {
            get { return docPreProcess.Value; }
        }

        private const string EmptyFillSymbols = "Fill symbols cannot be empty";
        private const string FontOutOfRange = "Font doesn't exist in current FontPack";
        private const string NullFillSymbols = "Fill symbols cannot be null";
        private const string Space = " ";

        private readonly StringBuilder currentLine;
        private readonly List<string> lines;
        private string fillSymbols;

        public IAlign Align { get; private set; }
        public string FillSymbols
        {
            get
            {
                return fillSymbols;
            }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(NullFillSymbols);
                }
                if (value == string.Empty)
                {
                    throw new ArgumentException(EmptyFillSymbols);
                }
                fillSymbols = value;
            }
        }

        private readonly string pagecutEsc;
        public FontPack Fonts { get; private set; }
        public ICharWidthProvider CharWidthProvider { get; private set; }
        public IAutoReplaceProvider AutoReplaceProvider { get; private set; }
        public ITextBlockFormatter TextBlockFormatter { get; set; }
        public Font CurrentFont { get; private set; }

        public int TotalLength
        {
            get
            {
                return SummarizedStoredLinesLength + CurrentLineLength;
            }
        }

        public bool RightToLeftSupported { get; private set; }

        protected int StoredLinesCount
        {
            get
            {
                return lines.Count;
            }
        }

        private bool StartLineWithFontEsc { get; set; }
        private int SummarizedStoredLinesLength { get; set; }
        private int MaxLineLength
        {
            get
            {
                return Math.Max(Math.Max(Fonts.Font0.Width, Fonts.Font1.Width), Fonts.Font2.Width) +
                       Math.Max(Math.Max(Fonts.Font0.Esc.Length, Fonts.Font1.Esc.Length), Fonts.Font2.Esc.Length);
            }
        }

        private int Position { get; set; }

        public Tape(FontPack fonts, ICharWidthProvider charWidthProvider, IAutoReplaceProvider autoReplaceProvider, [NotNull] string pagecutEsc, bool isRightToLeftSupported = false)
        {
            if (pagecutEsc == null)
                throw new ArgumentNullException("pagecutEsc");

            Fonts = fonts;
            CharWidthProvider = charWidthProvider;
            AutoReplaceProvider = autoReplaceProvider;

            Align = AlignLeft.Instance;
            currentLine = new StringBuilder(MaxLineLength);
            FillSymbols = Space;
            lines = new List<string>();
            SummarizedStoredLinesLength = 0;
            TextBlockFormatter = new WrapFormatter();

            SetFontInternal(Fonts.Font0);

            this.pagecutEsc = pagecutEsc;
            RightToLeftSupported = isRightToLeftSupported;
        }

        public virtual void AppendTextBlock(string text)
        {
            TextBlockFormatter.Format(this, text, Position, CurrentFontWidth);
        }

        public void AppendRawLine(string s)
        {
            NewParagraph(true);
            lines.Add(s);
        }

        public void AppendLineWithoutFormatting(string s)
        {
            NewParagraph(true);
            if (StartLineWithFontEsc)
            {
                lines.Add(CurrentFont.Esc + s);
                StartLineWithFontEsc = false;
            }
            else
            {
                lines.Add(s);
            }
        }

        public void StartNewLineWithFontEsc()
        {
            StartLineWithFontEsc = true;
        }

        public void AppendTextBlock(string format, object arg0)
        {
            AppendTextBlock(string.Format(format, arg0));
        }

        public void AppendTextBlock(string format, object arg0, object arg1)
        {
            AppendTextBlock(string.Format(format, arg0, arg1));
        }

        public void AppendTextBlock(string format, params object[] args)
        {
            AppendTextBlock(string.Format(format, args));
        }

        public void Clean()
        {
            ClearCurrentLine();
            lines.Clear();
        }

        public void Print(XmlNode node, Dictionary<string, ITag> tags)
        {
            Reset();
            try
            {
                node = PreProcessDocument(node);
                ValidateXml(node.OuterXml);
                tags[node.Name].Format(this, node, tags);
            }
            catch (Exception e)
            {
                var exsb = new StringBuilder();
                exsb.AppendFormat("Cannot print xml: {0}", node.OuterXml).AppendLine()
                    .AppendLine("Font sizes: ")
                    .AppendFormat("    Font0: {0}", Fonts.Font0.Width).AppendLine()
                    .AppendFormat("    Font1: {0}", Fonts.Font1.Width).AppendLine()
                    .AppendFormat("    Font2: {0}", Fonts.Font2.Width).AppendLine()
                    .AppendFormat("    BarCode: {0}", Fonts.BarCode != null && Fonts.BarCode.IsSupported).AppendLine()
                    .AppendFormat("    Logo: {0}", Fonts.Logo != null && Fonts.Logo.IsSupported).AppendLine()
                    .AppendFormat("    QRCode: {0}", Fonts.QRCode != null && Fonts.QRCode.IsSupported).AppendLine();

                exsb.AppendLine("Formatted lines: ");
                foreach (var line in lines)
                {
                    exsb.AppendLine(line);
                }

                exsb.AppendFormat("Current line: {0} //End of current line", currentLine).AppendLine();

                var newEx = new ArgumentOutOfRangeException(exsb.ToString(), e);
                throw newEx;
            }
        }

        private static XmlNode PreProcessDocument(XmlNode node)
        {
            var doc = new XmlDocument();
            using (var writer = doc.CreateNavigator().AppendChild())
                DocPreProcess.Transform(node, null, writer);
            return doc.FirstChild;
        }

        public void Print(XNode node, Dictionary<string, ITag> tags)
        {
            var reader = node.CreateReader();
            var doc = new XmlDocument();
            doc.Load(reader);
            Print(doc.DocumentElement, tags);
        }

        public List<string> GetLines()
        {
            var lines = new List<string>(this.lines);
            if (CurrentLineLength > 0)
            {
                lines.Add(GetFormattedLine());
            }
            return lines;
        }

        public void NewLine()
        {
            NewLine(true);
        }

        public int GetCharWidth(char c)
        {
            return CharWidthProvider.GetCharWidth(c);
        }

        public int GetCharsWidth(string s, int start, int width)
        {
            return s.Skip(start).Take(width).Sum(c => GetCharWidth(c));
        }

        public void NewParagraph()
        {
            NewParagraph(false);
        }

        public void Reset()
        {
            Align = AlignLeft.Instance;
            FillSymbols = Space;
            SummarizedStoredLinesLength = 0;
            TextBlockFormatter = new WrapFormatter();

            ClearCurrentLine();
            SetFont(Fonts.Font0);
            lines.Clear();
        }

        public void SetAlign(IAlign align)
        {
            NewParagraph(true);
            Align = align;
        }

        public virtual void SetFont(Font font)
        {
            SetFontInternal(font);
        }

        private string GetFormattedLine()
        {
            AutoReplaceProvider.GetAutoReplaceDictionary()
                               .Aggregate(currentLine, (key, value) => currentLine.Replace(value.Key, value.Value));
            var sb = new StringBuilder(currentLine.ToString());
            if (Align is AlignJustify)
            {
                AlignLeft.Instance.Format(sb, CurrentFontWidth, FillSymbols, CharWidthProvider);
            }
            else
            {
                Align.Format(sb, CurrentFontWidth, FillSymbols, CharWidthProvider);
            }
            if (StartLineWithFontEsc)
            {
                sb.Insert(0, CurrentFont.Esc);
            }
            return sb.ToString();
        }

        private void NewLine(bool ignoreIfLineEmpty)
        {
            if (CurrentLineLength == 0 && ignoreIfLineEmpty) { return; }

            Align.Format(currentLine, CurrentFontWidth, FillSymbols, CharWidthProvider);
            if (StartLineWithFontEsc)
            {
                currentLine.Insert(0, CurrentFont.Esc);
                StartLineWithFontEsc = false;
            }

            lines.Add(currentLine.ToString());
            SummarizedStoredLinesLength += CurrentLineLength;
            ClearCurrentLine();
        }

        private int CurrentFontWidth
        {
            get { return CurrentFont.Width; }
        }

        private void NewParagraph(bool ignoreIfLineEmpty)
        {
            if (Align is AlignJustify)
            {
                Align = AlignLeft.Instance;
                NewLine(ignoreIfLineEmpty);
                Align = AlignJustify.Instance;
            }
            else
            {
                NewLine(ignoreIfLineEmpty);
            }
        }

        private void SetFontInternal(Font font)
        {
            if (font != Fonts.Font0 && font != Fonts.Font1 && font != Fonts.Font2 && font != Fonts.BarCode && font != Fonts.Logo && font != Fonts.QRCode)
            {
                throw new ArgumentOutOfRangeException(FontOutOfRange);
            }
            NewParagraph(true);

            StartLineWithFontEsc = true;
            CurrentFont = font;
        }

        void ITextBlock.Append(string text, int start, int width)
        {
            currentLine.Append(text, start, width);
            UpdatePosition(text, start, width);
        }

        private void UpdatePosition(string text, int start, int width)
        {
            var tapeStringLength = GetCharsWidth(text, start, width);
            if (tapeStringLength + Position > CurrentFontWidth)
                throw new ArgumentOutOfRangeException();

            Position += tapeStringLength;
        }

        private void ClearCurrentLine()
        {
            currentLine.Remove(0, CurrentLineLength);
            Position = 0;
        }

        private int CurrentLineLength
        {
            get { return currentLine.Length; }
        }

        public void Pagecut()
        {
            lines.Add(pagecutEsc);
        }
    }
}
