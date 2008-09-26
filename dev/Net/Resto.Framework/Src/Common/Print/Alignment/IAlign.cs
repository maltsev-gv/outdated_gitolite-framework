using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resto.CashServer.Agent.Print.Alignment
{
    public interface IAlign
    {
        void Format(StringBuilder line, int width, string fillSymbols);
    }
}
