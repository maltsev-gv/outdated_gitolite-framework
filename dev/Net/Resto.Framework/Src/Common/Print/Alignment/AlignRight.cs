using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resto.CashServer.Agent.Print.Alignment
{
    public class AlignRight : AlignBase
    {
        public static readonly AlignRight Instance;

        private AlignRight() { }

        static AlignRight()
        {
            Instance = new AlignRight();
        }
        
        public override void Format(StringBuilder line, int width, string fillSymbols)
        {
            Fill(line, 0, width - line.Length, fillSymbols);
        }
    }
}
