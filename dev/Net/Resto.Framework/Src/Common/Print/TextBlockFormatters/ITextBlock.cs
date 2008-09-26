namespace Resto.CashServer.Agent.Print.TextBlockFormatters
{
    public interface ITextBlock
    {
        void Append(string text, int start, int width);
        void Append(string text);
        void NewLine();
        int LineLength { get; }
        int Position { get; }
    }
}
