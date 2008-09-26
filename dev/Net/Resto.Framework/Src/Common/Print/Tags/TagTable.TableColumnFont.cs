using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resto.CashServer.Agent.Print.VirtualTape;

namespace Resto.CashServer.Agent.Print.Tags
{
    public partial class TagTable
    {
        private class TableColumnFont : Font
        {
            public string ParentEsc { get; set; }

            public TableColumnFont(Font font)
            {
                Esc = string.Empty;
                ParentEsc = font.Esc;
                Width = font.Width;
            }
        }
    }
}
