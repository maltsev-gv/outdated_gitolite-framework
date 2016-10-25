using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Xsl;
using JetBrains.Annotations;
using Resto.Framework.Common.Print.Alignment;
using Resto.Framework.Common.Print.Tags;
using Resto.Framework.Common.Print.TextBlockFormatters;
using Resto.Framework.Common.Print.VirtualTape.Fonts;
using Resto.Framework.Properties;

namespace Resto.Framework.Common.Print.VirtualTape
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

        /// <summary>
        /// Текущая обрабатываемая строка. Назначение компонентов пары аналогично <see cref="ITape.GetLines"/>
        /// </summary>
        private readonly Pair<StringBuilder, StringBuilder> currentLine;

        /// <summary>
        /// Строки в чеке. Назначение компонентов пары в каждом элементе списка аналогично <see cref="ITape.GetLines"/>
        /// </summary>
        private readonly List<Pair<string, string>> lines;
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
                    throw new ArgumentNullException("value", NullFillSymbols);
                if (value == string.Empty)
                    throw new ArgumentOutOfRangeException("value", EmptyFillSymbols);

                fillSymbols = value;
            }
        }

        private readonly string pagecutEsc;
        public FontPack Fonts { get; private set; }
        public ICharWidthProvider CharWidthProvider { get; private set; }
        public ITextBlockFormatter TextBlockFormatter { get; set; }

        [NotNull]
        public Font CurrentFont { get; private set; }

        public int TotalLength
        {
            get { return SummarizedStoredLinesLength + CurrentLineTextLength + CurrentLineEscLength; }
        }

        public bool RightToLeftSupported { get; private set; }

        protected int StoredLinesCount
        {
            get { return lines.Count; }
        }

        private bool StartLineWithFontEsc { get; set; }
        private int SummarizedStoredLinesLength { get; set; }
        private int MaxLineLength
        {
            get
            {
                return
                    Math.Max(Math.Max(Fonts.Font0.Width, Fonts.Font1.Width), Fonts.Font2.Width) +
                    Math.Max(Math.Max(Fonts.Font0.Esc.Length, Fonts.Font1.Esc.Length), Fonts.Font2.Esc.Length);
            }
        }

        private int Position { get; set; }
        public Tape(FontPack fonts, ICharWidthProvider charWidthProvider, [NotNull] string pagecutEsc, bool isRightToLeftSupported = false)
        {
            if (pagecutEsc == null)
                throw new ArgumentNullException("pagecutEsc");

            Fonts = fonts;
            CharWidthProvider = charWidthProvider;

            Align = AlignLeft.Instance;
            currentLine = new Pair<StringBuilder, StringBuilder>(new StringBuilder(MaxLineLength), new StringBuilder());
            FillSymbols = Space;
            lines = new List<Pair<string, string>>();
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
            lines.Add(new Pair<string, string>(s, string.Empty));
        }

        public void AppendRawEsc(string s)
        {
            currentLine.Second.Append(s);
        }

        public void AppendLineWithoutFormatting(string s)
        {
            NewParagraph(true);
            if (StartLineWithFontEsc)
            {
                lines.Add(new Pair<string, string>(CurrentFont.Esc + s, string.Empty));
                StartLineWithFontEsc = false;
            }
            else
            {
                lines.Add(new Pair<string, string>(s, string.Empty));
            }
        }

        public void StartNewLineWithFontEsc()
        {
            StartLineWithFontEsc = true;
        }

        internal void AppendTextBlock(string format, object arg0)
        {
            AppendTextBlock(string.Format(format, arg0));
        }

        internal void AppendTextBlock(string format, params object[] args)
        {
            AppendTextBlock(string.Format(format, args));
        }

        internal void Clean()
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
                    exsb.AppendLine(line.First);
                }

                exsb.AppendFormat("Current line: {0} //End of current line", currentLine.First).AppendLine();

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

        public List<Pair<string, string>> GetLines()
        {
            var result = new List<Pair<string, string>>(lines);
            if (!CurrentLineEmpty)
                result.Add(GetFormattedLine());
            return result;
        }

        public void NewLine()
        {
            NewLine(true);
        }

        public int GetCharWidth(char c)
        {
            return CharWidthProvider.GetCharWidth(c);
        }

        private int GetCharsWidth(string s, int start, int width)
        {
            return s.Skip(start).Take(width).Sum(c => GetCharWidth(c));
        }

        public void NewParagraph()
        {
            NewParagraph(false);
        }

        internal void Reset()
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

        public virtual void SetFont([NotNull] Font font)
        {
            if (font == null)
                throw new ArgumentNullException("font");

            SetFontInternal(font);
        }

        private Pair<string, string> GetFormattedLine()
        {
            var sb = new StringBuilder(currentLine.First.ToString());
            if (Align is AlignJustify)
                AlignLeft.Instance.Format(sb, CurrentFontWidth, FillSymbols, CharWidthProvider);
            else
                Align.Format(sb, CurrentFontWidth, FillSymbols, CharWidthProvider);

            if (StartLineWithFontEsc)
                sb.Insert(0, CurrentFont.Esc);

            return new Pair<string, string>(sb.ToString(), currentLine.Second.ToString());
        }

        private void NewLine(bool ignoreIfLineEmpty)
        {
            if (CurrentLineEmpty && ignoreIfLineEmpty)
                return;

            var currentLineText = currentLine.First;

            Align.Format(currentLineText, CurrentFontWidth, FillSymbols, CharWidthProvider);
            if (StartLineWithFontEsc)
            {
                currentLineText.Insert(0, CurrentFont.Esc);
                StartLineWithFontEsc = false;
            }

            lines.Add(new Pair<string, string>(currentLineText.ToString(), currentLine.Second.ToString()));
            SummarizedStoredLinesLength += CurrentLineTextLength + CurrentLineEscLength;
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

        private void SetFontInternal([NotNull] Font font)
        {
            Debug.Assert(font != null);

            if (!Fonts.ContainsFont(font))
                throw new ArgumentOutOfRangeException(FontOutOfRange);

            NewParagraph(true);

            StartLineWithFontEsc = true;
            CurrentFont = font;
        }

        void ITextBlock.Append(string text, int start, int width)
        {
            currentLine.First.Append(text, start, width);
            UpdatePosition(text, start, width);
        }

        private void UpdatePosition(string text, int start, int width)
        {
            var tapeStringLength = GetCharsWidth(text, start, width);
            if (tapeStringLength + Position > CurrentFontWidth)
                throw new ArgumentOutOfRangeException(string.Format("Invalid text position: text = '{0}', start = {1}, width = {2}, tapeStringLength = {3}, Position = {4}, CurrentFontWidth = {5}",
                    text, start, width, tapeStringLength, Position, CurrentFontWidth));

            Position += tapeStringLength;
        }

        private void ClearCurrentLine()
        {
            currentLine.First.Clear();
            currentLine.Second.Clear();
            Position = 0;
        }

        private int CurrentLineTextLength
        {
            get { return currentLine.First.Length; }
        }

        private int CurrentLineEscLength
        {
            get { return currentLine.Second.Length; }
        }

        private bool CurrentLineEmpty
        {
            get { return CurrentLineTextLength == 0 && CurrentLineEscLength == 0; }
        }

        public void Pagecut()
        {
            lines.Add(new Pair<string, string>(pagecutEsc, string.Empty));
        }
    }
}