using System;

namespace Resto.CashServer.Agent.Print.TextBlockFormatters
{
    public class WrapFormatter : ITextBlockFormatter
    {
        public static readonly WrapFormatter Instance;
        static WrapFormatter()
        {
            Instance = new WrapFormatter();
        }

        private WrapFormatter() { }
        
        public void Format(ITextBlock textBlock, string text)
        {
            var start = 0;
            var length = Math.Min(textBlock.LineLength - textBlock.Position, text.Length - start);
            while (start < text.Length)
            {
                if (start > 0 || length == 0)
                {
                    textBlock.NewLine();
                    length = Math.Min(textBlock.LineLength, text.Length - start);
                }
                textBlock.Append(text, start, length);
                start += length;
            }
        }
    }
}
