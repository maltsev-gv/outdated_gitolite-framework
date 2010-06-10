using System;

namespace Resto.CashServer.Agent.Print.TextBlockFormatters
{
    public class CutFormatter : ITextBlockFormatter
    {
        public void Format(ITextBlock textBlock, string text, int position, int lineLength)
        {
            var tapeLength = 0;
            var textLength = 0;
            if (lineLength == position)
            {
                textBlock.NewLine();
                for (var i = 0; i < text.Length; i++)
                {
                    var charWidth = textBlock.GetCharWidth(text[i]);
                    if (tapeLength + charWidth > lineLength)
                        break;
                    tapeLength += charWidth;
                    textLength++;
                }
            }
            else
            {
                for (var i = 0; i < text.Length; i++)
                {
                    var charWidth = textBlock.GetCharWidth(text[i]);
                    if (tapeLength + charWidth > lineLength - position)
                        break;
                    tapeLength += charWidth;
                    textLength++;
                }
            }
            textBlock.Append(text, 0, textLength);
        }
    }
}
