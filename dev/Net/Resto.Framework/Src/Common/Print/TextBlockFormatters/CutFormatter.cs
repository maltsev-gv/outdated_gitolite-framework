using System;

namespace Resto.CashServer.Agent.Print.TextBlockFormatters
{
    public class CutFormatter : ITextBlockFormatter
    {
        public static readonly CutFormatter Instance;
        static CutFormatter()
        {
            Instance = new CutFormatter();
        }

        private CutFormatter() { }

        public void Format(ITextBlock textBlock, string text)
        {
            if (textBlock.Position == textBlock.LineLength)
            {
                textBlock.NewLine();
            }
            var length = Math.Min(textBlock.LineLength - textBlock.Position, text.Length);
            textBlock.Append(text.Substring(0, length));
        }
    }
}
