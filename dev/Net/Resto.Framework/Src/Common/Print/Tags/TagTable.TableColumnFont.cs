using Resto.CashServer.Agent.Print.VirtualTape;

namespace Resto.CashServer.Agent.Print.Tags
{
    public sealed partial class TagTable
    {
        private sealed class TableColumnFont : Font
        {
            public string ParentEsc { get; private set; }

            public TableColumnFont(Font font)
            {
                Esc = string.Empty;
                ParentEsc = font.Esc;
                Width = font.Width;
            }
        }
    }
}
