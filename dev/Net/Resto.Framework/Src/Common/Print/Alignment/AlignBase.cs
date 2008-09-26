using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Resto.CashServer.Agent.Print.Alignment
{
    public abstract class AlignBase : IAlign
    {
        public abstract void Format(StringBuilder line, int width, string fillSymbols);
        protected static void Fill(StringBuilder line, int start, int length, string symbols)
        {
            var count = length/symbols.Length;
            line.Insert(start, symbols, count);
            start += count*symbols.Length;
            length -= count*symbols.Length;
            line.Insert(start, symbols.Substring(0, length));
        }
    }
}
