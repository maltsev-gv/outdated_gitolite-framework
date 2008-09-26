using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resto.CashServer.Agent.Print.Alignment
{
    public class AlignCenter : AlignBase
    {
        public static readonly AlignCenter Instance;

        private AlignCenter() { }

        static AlignCenter()
        {
            Instance = new AlignCenter();
        }
        
        public override void Format(StringBuilder line, int width, string fillSymbols)
        {
            var leftLength = (width - line.Length)/2;
            var rigthLength = width - line.Length - leftLength;
            var leftStart = 0;
            var rightStart = leftLength + line.Length;

            Fill(line, leftStart, leftLength, fillSymbols);
            Fill(line, rightStart, rigthLength, fillSymbols);
        }
    }
}
