using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using Resto.CashServer.Agent.Print.Alignment;
using Resto.CashServer.Agent.Print.Tags;
using Resto.CashServer.Agent.Print.TextBlockFormatters;

namespace Resto.CashServer.Agent.Print.VirtualTape
{
    public class Tape : ITape, ITextBlock
    {
        private const string EMPTY_FILL_SYMBOLS = "Fill symbols cannot be empty";
        private const string FONT_OUT_OF_RANGE = "Font doesn't exist in current FontPack";
        private const string NULL_FILL_SYMBOLS = "Fill symbols cannot be null";
        private const string SPACE = " ";
        
        private readonly StringBuilder CurrentLine;
        private readonly List<string> Lines;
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
                    throw new ArgumentNullException(NULL_FILL_SYMBOLS);
                }
                if (value == string.Empty)
                {
                    throw new ArgumentException(EMPTY_FILL_SYMBOLS);
                }
                fillSymbols = value;
            }
        }
        public FontPack Fonts { get; private set; }
        public ITextBlockFormatter TextBlockFormatter { get; set; }
        public Font CurrentFont { get; private set; }
        public int TotalLength
        {
            get
            {
                return SummarizedStoredLinesLength + CurrentLine.Length;
            }
        }
        public BarCodeFormatter BarCodeFormatter { get; private set; }

        protected int StoredLinesCount
        {
            get
            {
                return Lines.Count;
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

        private int Position
        {
            get
            {
                return CurrentLine.Length;
            }
        }

        int ITextBlock.LineLength
        {
            get { return CurrentFont.Width; }
        }

        int ITextBlock.Position
        {
            get { return Position; }
        }

        public Tape(FontPack fonts, BarCodeFormatter barCodeFormatter)
        {
            Fonts = fonts;
            BarCodeFormatter = barCodeFormatter;

            Align = AlignLeft.Instance;
            CurrentLine = new StringBuilder(MaxLineLength);
            FillSymbols = SPACE;
            Lines = new List<string>();
            SummarizedStoredLinesLength = 0;
            TextBlockFormatter = WrapFormatter.Instance;

            SetFontInternal(Fonts.Font0);
        }

        public Tape(FontPack fonts)
            : this(fonts, new BarCodeFormatter(string.Empty, string.Empty, false))
        {
        }

        public virtual void AppendTextBlock(string text)
        {
            TextBlockFormatter.Format(this, text);
        }

        public void AppendLineWithoutFormatting(string s)
        {
            NewParagraph(true);
            if (StartLineWithFontEsc)
            {
                Lines.Add(CurrentFont.Esc + s);
                StartLineWithFontEsc = false;
            }
            else
            {
                Lines.Add(s);
            }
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
            CurrentLine.Remove(0, CurrentLine.Length);
            Lines.Clear();
        }
        
        public void Print(XmlNode node, Dictionary<string, ITag> tags)
        {
            Reset();
            try
            {
                tags[node.Name].Format(this, node, tags);
            } 
            catch (Exception e)
            {
                throw new Exception("Cannot print xml: " + node.OuterXml, e);   
            }
        }

        public void Print(XNode node, Dictionary<string, ITag> tags)
        {
            XmlReader reader = node.CreateReader();
            var doc = new XmlDocument();
            doc.Load(reader);
            Print(doc.DocumentElement, tags);
        }

        public List<string> GetLines()
        {
            var lines = new List<string>(Lines);
            if (Position > 0)
            {
                lines.Add(GetFormattedLine());
            }
            return lines;
        }

        public void NewLine()
        {
            NewLine(true);
        }

        public void NewParagraph()
        {
            NewParagraph(false);
        }

        public void Reset()
        {
            Align = AlignLeft.Instance;
            FillSymbols = SPACE;
            SummarizedStoredLinesLength = 0;
            TextBlockFormatter = WrapFormatter.Instance;

            CurrentLine.Remove(0, CurrentLine.Length);
            SetFont(Fonts.Font0);
            Lines.Clear();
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
            var sb = new StringBuilder(CurrentLine.ToString());
            if (Align is AlignJustify)
            {
                AlignLeft.Instance.Format(sb, CurrentFont.Width, FillSymbols);
            }
            else
            {
                Align.Format(sb, CurrentFont.Width, FillSymbols);
            }
            if (StartLineWithFontEsc)
            {
                sb.Insert(0, CurrentFont.Esc);
            }
            return sb.ToString();
        }

        private void NewLine(bool ignoreIfLineEmpty)
        {
            if (Position == 0 && ignoreIfLineEmpty) { return; }

            Align.Format(CurrentLine, CurrentFont.Width, FillSymbols);
            if (StartLineWithFontEsc)
            {
                CurrentLine.Insert(0, CurrentFont.Esc);
                StartLineWithFontEsc = false;
            }

            Lines.Add(CurrentLine.ToString());
            SummarizedStoredLinesLength += CurrentLine.Length;
            CurrentLine.Remove(0, CurrentLine.Length);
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
            if (font != Fonts.Font0 && font != Fonts.Font1 && font != Fonts.Font2)
            {
                throw new ArgumentOutOfRangeException(FONT_OUT_OF_RANGE);
            }
            NewParagraph(true);

            StartLineWithFontEsc = true;
            CurrentFont = font;
        }

        void ITextBlock.Append(string text)
        {
            CurrentLine.Append(text);
        }

        void ITextBlock.Append(string text, int start, int width)
        {
            CurrentLine.Append(text, start, width);
        }

        /// <summary>
        /// Добавляем штрих-код
        /// </summary>
        /// <param name="data">штрих-код</param>
        public void AddBarCode(string data)
        {
            // Если устройство не печатает штрих-коды, ничего не делаем
            if (!BarCodeFormatter.NeedToPrint)
            {
                return;
            }

            CurrentLine.Append("\n");
            CurrentLine.Append(BarCodeFormatter.Begin);
            CurrentLine.Append(data);
            CurrentLine.Append(BarCodeFormatter.End);
            CurrentLine.Append("\n");
        }
    }
}
