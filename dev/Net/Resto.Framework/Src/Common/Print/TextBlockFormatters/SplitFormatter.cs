using System;
using System.Globalization;
using System.Linq;

namespace Resto.CashServer.Agent.Print.TextBlockFormatters
{
    public class SplitFormatter : ITextBlockFormatter
    {
        private const int LINE_START_DEFAULT = 0;
        private const int WHITE_SPACE_DEFAULT_INDEX = -1;

        private static readonly char[] NoBreakSpace;
        public static readonly SplitFormatter Instance;

        private int CharIndex { get; set; }
        private int LineLength { get; set; }
        private int LineStart { get; set; }
        private ITextBlock TextBlock { get; set; }
        private string Text { get; set; }
        private int WhiteSpaceSequenceStart { get; set; }
        private int WhiteSpaceSequenceEnd { get; set; }

        private bool IsRemainLengthExceeded
        {
            get { return CharIndex - LineStart >= RemainLength; }
        }

        private bool IsWordExceededLineLength
        {
            get { return CharIndex - WhiteSpaceSequenceStart > LineLength; }
        }

        private bool IsLastChar
        {
            get { return CharIndex + 1 == Text.Length; }
        }

        private bool IsLineOfSpacesBeforeCurrentChar
        {
            get { return WhiteSpaceSequenceStart <= LineStart && WhiteSpaceSequenceEnd == CharIndex - 1; }
        }

        private bool IsCurrentCharAfterSpaces
        {
            get { return WhiteSpaceSequenceEnd == CharIndex - 1; }
        }


        private int RemainLength
        {
            get { return LineLength - TextBlock.Position; }
        }

        static SplitFormatter()
        {
            NoBreakSpace = new[] { '\u00A0', '\u202F', '\u2060', '\uFEFF' };
            Instance = new SplitFormatter();
        }

        private SplitFormatter() { }

        private readonly object syncRoot = new object();

        public void Format(ITextBlock textBlock, string text)
        {
            //TODO: [ASh] Заплатка, нужно комплексное решение, лучше фабрика тэгов
            lock (syncRoot) 
            {
                TextBlock = textBlock;
                Text = text;

                Reset();

                for (CharIndex = 0; CharIndex < Text.Length; CharIndex++)
                {
                    HandleChar();
                }
                EnsureLastLineAppended();
            }
        }

        private void BreakLine()
        {
            if (IsWordExceededLineLength)
            {
                TextBlock.Append(Text, LineStart, LineLength);
                HandleRN();
                LineStart = CharIndex;
            }
            else if (WhiteSpaceSequenceStart >= 0)
            {
                if (WhiteSpaceSequenceStart > LineStart)
                {
                    TextBlock.Append(Text, LineStart, WhiteSpaceSequenceStart - LineStart);
                }
                LineStart = WhiteSpaceSequenceEnd + 1;
            }
            TextBlock.NewLine();
        }

        private void EnsureLastLineAppended()
        {
            if (Text.Length == LineStart) { return; }

            if (WhiteSpaceSequenceEnd != Text.Length - 1 || LineStart == WhiteSpaceSequenceStart)
            {
                TextBlock.Append(Text, LineStart, Text.Length - LineStart);
            }
            else
            {
                TextBlock.Append(Text, LineStart, WhiteSpaceSequenceStart - LineStart);
            }
        }

        private void HandleChar()
        {
            if (IsLineSeparator(CharIndex))
            {
                var lineLength = GetLineLengthBeforeLineBreak();
                if (!IsLineOfSpacesBeforeCurrentChar) { TextBlock.Append(Text, LineStart, lineLength); }
                HandleRN();
                LineStart = CharIndex + 1;
                TextBlock.NewLine();

                if (IsLastChar) { return; }
            }
            
            if (IsWhiteSpace(CharIndex))
            {
                UpdateWhiteSpaceSequence();
            }

            if (IsRemainLengthExceeded)
            {
                BreakLine();
            }
        }

        private int GetLineLengthBeforeLineBreak() 
        {
            return IsCurrentCharAfterSpaces ? WhiteSpaceSequenceStart - LineStart : CharIndex - LineStart;
        }

        private void HandleRN()
        {
            if (Text[CharIndex] == '\r' && Text[CharIndex + 1] == '\n')
            {
                CharIndex++;
            }
        }

        private bool IsLineSeparator(int index)
        {
            var c = Text[index];
            return char.GetUnicodeCategory(c) == UnicodeCategory.LineSeparator || c == '\r' || c == '\n';
        }

        private bool IsWhiteSpace(int index)
        {
            var c = Text[index];
            return char.GetUnicodeCategory(c) == UnicodeCategory.SpaceSeparator && !NoBreakSpace.Contains(c);
        }

        private void Reset()
        {
            LineStart = LINE_START_DEFAULT;
            WhiteSpaceSequenceStart = WHITE_SPACE_DEFAULT_INDEX;
            WhiteSpaceSequenceEnd = WHITE_SPACE_DEFAULT_INDEX;
            LineLength = TextBlock.LineLength;
        }

        private void UpdateWhiteSpaceSequence()
        {
            WhiteSpaceSequenceStart = CharIndex;
            while (CharIndex + 1 < Text.Length && IsWhiteSpace(CharIndex + 1))
            {
                CharIndex++;
            }
            WhiteSpaceSequenceEnd = CharIndex;
        }
    }
}
